using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

namespace PublishingSystem;

/// <summary>
/// Лабораторна №9: формування п'яти звітів з MySQL у відкритих форматах
/// Office Open XML (.docx/.xlsx). Використовуються шаблони із rep_copy;
/// Microsoft Office та застарілі COM-бібліотеки для створення файлів не потрібні.
/// </summary>
internal static class OfficeReports
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");
    private static readonly XNamespace Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    private static readonly XNamespace Sheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace Chart = "http://schemas.openxmlformats.org/drawingml/2006/chart";

    private static string Template(string filename)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "rep_copy", filename);
        if (!File.Exists(path))
            throw new FileNotFoundException("Не знайдено шаблон звіту: " + path);
        return path;
    }

    private static string NewReportPath(string prefix, string extension)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "rep");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid().ToString("N")[..6]}{extension}");
    }

    private static decimal Money(object value) => Convert.ToDecimal(value, CultureInfo.InvariantCulture);
    private static string Amount(object value) => Money(value).ToString("N2", Ukrainian);
    private static string Currency(object value) => Amount(value) + " грн";
    private static string Text(object? value) => value is null or DBNull ? "" : Convert.ToString(value, Ukrainian) ?? "";
    private static string Date(object value) => value is DBNull ? "—" : Convert.ToDateTime(value).ToString("dd.MM.yyyy HH:mm", Ukrainian);

    public static string GenerateOrderSpecification(long orderId)
    {
        var head = Database.Query(
            "SELECT o.OrderId,o.OrderDate,o.ExecutionDate,o.OrderStatus,o.DeliveryMethod," +
            "c.CustomerName,c.Phone,c.Email FROM orders o " +
            "JOIN customers c ON c.CustomerId=o.CustomerId " +
            "WHERE o.OrderId=@id",
            new[] { new MySqlParameter("@id", orderId) });
        if (head.Rows.Count != 1)
            throw new InvalidOperationException("Замовлення №" + orderId + " не знайдено.");
        var lines = Database.Query(
            "SELECT b.Title, oi.Quantity,oi.SalePrice,oi.Discount," +
            "ROUND(oi.Quantity*oi.SalePrice*(1-oi.Discount/100),2) AS LineTotal " +
            "FROM orderitems oi JOIN books b ON b.BookId=oi.BookId " +
            "WHERE oi.OrderId=@id ORDER BY oi.OrderItemId",
            new[] { new MySqlParameter("@id", orderId) });

        decimal sum = lines.Rows.Cast<DataRow>().Sum(row => Money(row["LineTotal"]));
        DataRow o = head.Rows[0];
        var fields = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["order_number"] = Text(o["OrderId"]),
            ["order_date"] = Date(o["OrderDate"]),
            ["execution_date"] = Date(o["ExecutionDate"]),
            ["customer"] = Text(o["CustomerName"]),
            ["phone"] = string.IsNullOrWhiteSpace(Text(o["Phone"])) ? "—" : Text(o["Phone"]),
            ["email"] = string.IsNullOrWhiteSpace(Text(o["Email"])) ? "—" : Text(o["Email"]),
            ["status"] = Text(o["OrderStatus"]),
            ["delivery"] = Text(o["DeliveryMethod"]),
            ["total"] = Currency(sum)
        };
        var result = NewReportPath("Специфікація_замовлення_" + orderId, ".docx");
        CopyOfficePackage(Template("order_specification.docx"), result,
            (name, input) => name == "word/document.xml" ? FillWord(input, fields, lines) : null);
        return result;
    }

    private static byte[] FillWord(Stream input, Dictionary<string, string> fields, DataTable lines)
    {
        XDocument doc = XDocument.Load(input, LoadOptions.PreserveWhitespace);
        var bookmarkNames = doc.Descendants(Word + "bookmarkStart")
            .Select(b => (string?)b.Attribute(Word + "name")).ToHashSet(StringComparer.Ordinal);
        foreach (var name in fields.Keys)
            if (!bookmarkNames.Contains(name))
                throw new InvalidDataException("У шаблоні Word немає закладки: " + name);
        var sampleRow = doc.Descendants(Word + "tr")
            .FirstOrDefault(r => r.Descendants(Word + "t").Any(t => t.Value.Contains("{{line_no}}")));
        if (sampleRow == null)
            throw new InvalidDataException("У шаблоні Word немає рядка з позиціями замовлення.");
        int rowNumber = 0;
        foreach (DataRow item in lines.Rows)
        {
            rowNumber++;
            var row = new XElement(sampleRow);
            var values = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["line_no"] = rowNumber.ToString(Ukrainian),
                ["line_title"] = Text(item["Title"]),
                ["line_qty"] = Text(item["Quantity"]),
                ["line_price"] = Amount(item["SalePrice"]),
                ["line_discount"] = Amount(item["Discount"]),
                ["line_total"] = Amount(item["LineTotal"])
            };
            ReplaceTokens(row, values);
            sampleRow.AddBeforeSelf(row);
        }
        if (rowNumber == 0)
        {
            var row = new XElement(sampleRow);
            ReplaceTokens(row, new Dictionary<string, string>
            {
                ["line_no"] = "—", ["line_title"] = "Позиції замовлення відсутні",
                ["line_qty"] = "", ["line_price"] = "", ["line_discount"] = "", ["line_total"] = ""
            });
            sampleRow.AddBeforeSelf(row);
        }
        sampleRow.Remove();
        ReplaceTokens(doc.Root!, fields);
        var leftovers = doc.Descendants(Word + "t")
            .Select(t => t.Value).Where(s => s.Contains("{{", StringComparison.Ordinal)).ToArray();
        if (leftovers.Length != 0)
            throw new InvalidDataException("У шаблоні Word залишилися незаповнені поля: " + string.Join(", ", leftovers));
        return XmlBytes(doc);
    }

    private static void ReplaceTokens(XElement element, IDictionary<string, string> values)
    {
        foreach (var text in element.Descendants(Word + "t"))
        {
            string result = text.Value;
            foreach (var (key, value) in values)
                result = result.Replace("{{" + key + "}}", value, StringComparison.Ordinal);
            text.Value = result;
        }
    }

    public static string GenerateTopBooks() => GenerateExcel(
        "top_books.xlsx", "Рейтинг_продажів_книг",
        "SELECT b.Title AS Name,SUM(oi.Quantity) AS Quantity " +
        "FROM orders o JOIN orderitems oi ON oi.OrderId=o.OrderId " +
        "JOIN books b ON b.BookId=oi.BookId WHERE o.OrderStatus='Виконано' " +
        "GROUP BY b.BookId,b.Title ORDER BY Quantity DESC,b.Title LIMIT 10",
        new[] { "Name", "Quantity" }, new[] { false, true });

    public static string GenerateTopPrinters() => GenerateExcel(
        "top_printers.xlsx", "Рейтинг_друкарень",
        "SELECT p.PrinterName AS Name,SUM(pr.CopiesCount) AS Quantity " +
        "FROM printruns pr JOIN printers p ON p.PrinterId=pr.PrinterId " +
        "WHERE pr.ReceiveDate IS NOT NULL " +
        "GROUP BY p.PrinterId,p.PrinterName ORDER BY Quantity DESC,p.PrinterName LIMIT 10",
        new[] { "Name", "Quantity" }, new[] { false, true });

    public static string GenerateTopCustomers() => GenerateExcel(
        "top_customers.xlsx", "Рейтинг_замовників",
        "SELECT c.CustomerName AS Name," +
        "ROUND(SUM(oi.Quantity*oi.SalePrice*(1-oi.Discount/100)),2) AS Revenue " +
        "FROM orders o JOIN customers c ON c.CustomerId=o.CustomerId " +
        "JOIN orderitems oi ON oi.OrderId=o.OrderId WHERE o.OrderStatus='Виконано' " +
        "GROUP BY c.CustomerId,c.CustomerName ORDER BY Revenue DESC,c.CustomerName LIMIT 10",
        new[] { "Name", "Revenue" }, new[] { false, true });

    public static string GenerateStock() => GenerateExcel(
        "stock.xlsx", "Залишки_складу",
        "SELECT Title,StockOnHand,Reserved,Available,MinimumStock,StockStatus " +
        "FROM vw_bookstock ORDER BY Title",
        new[] { "Title", "StockOnHand", "Reserved", "Available", "MinimumStock", "StockStatus" },
        new[] { false, true, true, true, true, false });

    private static string GenerateExcel(string template, string name, string sql,
        string[] fields, bool[] numeric)
    {
        var data = Database.Query(sql);
        var result = NewReportPath(name, ".xlsx");
        CopyOfficePackage(Template(template), result, (entry, input) =>
        {
            if (entry == "xl/worksheets/sheet1.xml")
                return FillSheet(input, data, fields, numeric);
            if (entry.StartsWith("xl/charts/chart", StringComparison.Ordinal)
                && entry.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                return UpdateChart(input, Math.Max(6, data.Rows.Count + 5));
            return null;
        });
        return result;
    }

    private static byte[] FillSheet(Stream input, DataTable data, string[] fields, bool[] numeric)
    {
        XDocument doc = XDocument.Load(input, LoadOptions.PreserveWhitespace);
        var root = doc.Root ?? throw new InvalidDataException("Пошкоджений шаблон Excel.");
        var sheetData = root.Element(Sheet + "sheetData")
            ?? throw new InvalidDataException("У шаблоні немає аркуша даних.");
        var prototype = sheetData.Elements(Sheet + "row")
            .Where(r => (int?)r.Attribute("r") == 6 || (int?)r.Attribute("r") == 7)
            .ToDictionary(r => (int)r.Attribute("r")!, r => new XElement(r));
        if (!prototype.ContainsKey(6))
            throw new InvalidDataException("У шаблоні Excel відсутній зразок рядка 6.");
        foreach (var row in sheetData.Elements(Sheet + "row")
                     .Where(r => (int?)r.Attribute("r") >= 6).ToArray()) row.Remove();

        // Дата генерації відображається на окремому рядку.
        var dateRow = sheetData.Elements(Sheet + "row")
            .FirstOrDefault(r => (int?)r.Attribute("r") == 4);
        if (dateRow == null)
        {
            dateRow = new XElement(Sheet + "row", new XAttribute("r", 4));
            var nextRow = sheetData.Elements(Sheet + "row")
                .FirstOrDefault(r => (int?)r.Attribute("r") == 5);
            if (nextRow == null) sheetData.Add(dateRow);
            else nextRow.AddBeforeSelf(dateRow);
        }
        dateRow.Elements(Sheet + "c").Remove();
        dateRow.Add(CreateExcelCell(4, 1, "Сформовано: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm", Ukrainian), false, null));

        for (int i = 0; i < data.Rows.Count; i++)
        {
            int rowIndex = i + 6;
            XElement pattern = prototype.TryGetValue(rowIndex % 2 == 0 ? 6 : 7, out var p) ? p : prototype[6];
            var row = new XElement(Sheet + "row", new XAttribute("r", rowIndex));
            var patternCells = pattern.Elements(Sheet + "c").ToArray();
            for (int col = 0; col < fields.Length; col++)
            {
                string? style = col < patternCells.Length ? (string?)patternCells[col].Attribute("s") : null;
                row.Add(CreateExcelCell(rowIndex, col + 1, data.Rows[i][fields[col]], numeric[col], style));
            }
            sheetData.Add(row);
        }
        int lastRow = Math.Max(6, 5 + data.Rows.Count);
        var filter = root.Element(Sheet + "autoFilter");
        filter?.SetAttributeValue("ref", $"A5:{Column(fields.Length)}{lastRow}");
        var dimension = root.Element(Sheet + "dimension");
        dimension?.SetAttributeValue("ref", $"A1:{Column(fields.Length)}{lastRow}");
        return XmlBytes(doc);
    }

    private static XElement CreateExcelCell(int row, int col, object? value, bool numeric, string? style)
    {
        var cell = new XElement(Sheet + "c", new XAttribute("r", Column(col) + row));
        if (!string.IsNullOrEmpty(style)) cell.SetAttributeValue("s", style);
        if (numeric)
        {
            cell.SetAttributeValue("t", "n");
            var number = value is null or DBNull ? "0" : Money(value).ToString(CultureInfo.InvariantCulture);
            cell.Add(new XElement(Sheet + "v", number));
        }
        else
        {
            cell.SetAttributeValue("t", "inlineStr");
            var text = new XElement(Sheet + "t", Text(value));
            if (Text(value).StartsWith(' ') || Text(value).EndsWith(' '))
                text.SetAttributeValue(XNamespace.Xml + "space", "preserve");
            cell.Add(new XElement(Sheet + "is", text));
        }
        return cell;
    }

    private static string Column(int number)
    {
        string result = "";
        while (number > 0)
        {
            number--;
            result = (char)('A' + number % 26) + result;
            number /= 26;
        }
        return result;
    }

    // Діаграма на власному аркуші має посилання на комірки "Дані".
    // Для звіту складу діапазон змінюється автоматично за кількістю книжок.
    private static byte[] UpdateChart(Stream input, int lastRow)
    {
        XDocument doc = XDocument.Load(input, LoadOptions.PreserveWhitespace);
        foreach (var formula in doc.Descendants(Chart + "f"))
            formula.Value = Regex.Replace(formula.Value, @"(\$[A-Z]+\$)15\b",
                m => m.Groups[1].Value + lastRow.ToString(CultureInfo.InvariantCulture));
        return XmlBytes(doc);
    }

    private static byte[] XmlBytes(XDocument document)
    {
        using var memory = new MemoryStream();
        using (var writer = XmlWriter.Create(memory, new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(false),
            Indent = false,
            CloseOutput = false
        })) document.Save(writer);
        return memory.ToArray();
    }

    private static void CopyOfficePackage(string template, string output,
        Func<string, Stream, byte[]?> replacement)
    {
        // Новий ZIP-пакет із збереженням усіх зв'язків графіків, стилів і картинок.
        // За помилки неповний файл не залишається в папці звітів.
        try
        {
            using var source = ZipFile.OpenRead(template);
            using var destination = ZipFile.Open(output, ZipArchiveMode.Create);
            foreach (var entry in source.Entries)
            {
                var target = destination.CreateEntry(entry.FullName, CompressionLevel.Optimal);
                if (entry.FullName.EndsWith('/')) continue;
                using var input = entry.Open();
                using var stream = target.Open();
                byte[]? updated = replacement(entry.FullName, input);
                if (updated == null) input.CopyTo(stream);
                else stream.Write(updated, 0, updated.Length);
            }
        }
        catch
        {
            if (File.Exists(output)) File.Delete(output);
            throw;
        }
    }

    public static void SaveAndOpen(Func<string> generator)
    {
        try
        {
            string path = generator();
            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                MessageBox.Show("Звіт сформовано та збережено:\n" + path,
                    "Звіти", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Звіт успішно збережено:\n" + path +
                    "\n\nДля відкриття файлу потрібна програма для перегляду документів Word/Excel.",
                    "Звіти", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося сформувати звіт:\n" + ex.Message,
                "Помилка звіту", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

internal static class ReportsMenu
{
    public static void Attach(ToolStripMenuItem reports)
    {
        reports.DropDownItems.Clear();
        reports.DropDownItems.Add("Специфікація замовлення (Word)", null,
            (_, _) => WindowManager.Open("report:chooseorder", () => new OrderReportPickerForm()));
        reports.DropDownItems.Add(new ToolStripSeparator());
        reports.DropDownItems.Add("Рейтинг продажів книг (Excel)", null,
            (_, _) => OfficeReports.SaveAndOpen(OfficeReports.GenerateTopBooks));
        reports.DropDownItems.Add("Рейтинг друкарень (Excel)", null,
            (_, _) => OfficeReports.SaveAndOpen(OfficeReports.GenerateTopPrinters));
        reports.DropDownItems.Add("Рейтинг замовників (Excel)", null,
            (_, _) => OfficeReports.SaveAndOpen(OfficeReports.GenerateTopCustomers));
        reports.DropDownItems.Add("Залишки книг на складі (Excel)", null,
            (_, _) => OfficeReports.SaveAndOpen(OfficeReports.GenerateStock));
    }
}

/// <summary>Вибір замовлення без блокування інших вікон програми.</summary>
internal sealed class OrderReportPickerForm : Form
{
    private readonly ComboBox orders = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Location = new Point(18, 47), Size = new Size(530, 27)
    };

    public OrderReportPickerForm()
    {
        Text = "Специфікація замовлення — Word";
        BackColor = SystemColors.Control;
        ClientSize = new Size(570, 135);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(new Label
        {
            Text = "Оберіть замовлення для формування документа:",
            Location = new Point(18, 16), Size = new Size(510, 22)
        });
        Controls.Add(orders);
        var create = new Button
        {
            Text = "Сформувати Word", Location = new Point(338, 90), Size = new Size(210, 30)
        };
        create.Click += (_, _) =>
        {
            if (orders.SelectedValue is not long and not int and not uint and not ulong)
            {
                MessageBox.Show("Виберіть замовлення.");
                return;
            }
            long id = Convert.ToInt64(orders.SelectedValue);
            OfficeReports.SaveAndOpen(() => OfficeReports.GenerateOrderSpecification(id));
        };
        Controls.Add(create);
        Shown += (_, _) => LoadOrders();
        Activated += (_, _) => { if (orders.DataSource is null) LoadOrders(); };
    }

    private void LoadOrders()
    {
        try
        {
            DataTable table = Database.Query(
                "SELECT o.OrderId,CONCAT('№',o.OrderId,' — ',c.CustomerName," +
                "' (',DATE_FORMAT(o.OrderDate,'%d.%m.%Y'),')') AS Label " +
                "FROM orders o JOIN customers c ON c.CustomerId=o.CustomerId " +
                "ORDER BY o.OrderDate DESC,o.OrderId DESC");
            orders.DisplayMember = "Label";
            orders.ValueMember = "OrderId";
            orders.DataSource = table;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося завантажити замовлення: " + ex.Message);
        }
    }
}
