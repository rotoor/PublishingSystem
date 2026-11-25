using System.Data;
using MySql.Data.MySqlClient;

namespace PublishingSystem;

// Склад: верхня таблиця — залишки за книгами, нижня — журнал руху вибраної книги.
public partial class StockForm : Form
{
    private bool reloading;
    private bool dataInitialized;

    public StockForm()
    {
        InitializeComponent();
        booksGrid.SelectionChanged += (_, _) => LoadMovements();
        refreshButton.Click += (_, _) => RefreshStock();
        saveAdjustmentButton.Click += (_, _) => SaveAdjustment();
        saveMinimumButton.Click += (_, _) => SaveMinimum();
        Shown += (_, _) => { RefreshStock(); dataInitialized = true; };
        Activated += (_, _) => { if (dataInitialized && !reloading) RefreshStock(); };
    }

    private long? CurrentBookId
    {
        get
        {
            object? value = booksGrid.CurrentRow?.Cells["BookId"].Value;
            return value == null || value == DBNull.Value ? null : Convert.ToInt64(value);
        }
    }

    private void RefreshStock(long? keepBookId = null)
    {
        try
        {
            long? toSelect = keepBookId ?? CurrentBookId;
            var data = Database.Query("SELECT BookId,Title,StockOnHand,Reserved,Available,MinimumStock,StockStatus " +
                "FROM vw_bookstock ORDER BY Title");
            reloading = true;
            try
            {
                booksGrid.DataSource = data;
                foreach (var (column, label) in new Dictionary<string, string> {
                    {"BookId","Код"},{"Title","Книга"},{"StockOnHand","Фізичний залишок"},
                    {"Reserved","Зарезервовано"},{"Available","Доступно"},
                    {"MinimumStock","Мінімум"},{"StockStatus","Стан складу"} })
                {
                    if (booksGrid.Columns.Contains(column)) booksGrid.Columns[column].HeaderText = label;
                }
                foreach (DataGridViewRow row in booksGrid.Rows)
                {
                    string state = Convert.ToString(row.Cells["StockStatus"].Value) ?? "";
                    if (state is "Потрібна звірка" or "Нестача для резерву") row.DefaultCellStyle.BackColor = Color.MistyRose;
                    else if (state == "Замовити друк") row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                }
                if (booksGrid.Rows.Count > 0)
                {
                    int index = 0;
                    if (toSelect.HasValue)
                        foreach (DataGridViewRow row in booksGrid.Rows)
                            if (Convert.ToInt64(row.Cells["BookId"].Value) == toSelect.Value)
                            { index = row.Index; break; }
                    booksGrid.CurrentCell = booksGrid.Rows[index].Cells[0];
                    booksGrid.Rows[index].Selected = true;
                }
            }
            finally { reloading = false; }
            LoadMovements();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося завантажити склад. Перевірте таблицю stockmovements та представлення vw_bookstock.\n" + ex.Message);
        }
    }

    private void LoadMovements()
    {
        if (reloading) return;
        long? id = CurrentBookId;
        if (!id.HasValue)
        {
            movementsGrid.DataSource = null;
            selectedBookLabel.Text = "Оберіть книгу у верхній таблиці";
            saveAdjustmentButton.Enabled = false;
            saveMinimumButton.Enabled = false;
            return;
        }
        try
        {
            saveAdjustmentButton.Enabled = Database.CanWrite;
            saveMinimumButton.Enabled = Database.CanWrite;
            var row = booksGrid.CurrentRow!;
            string title = Convert.ToString(row.Cells["Title"].Value) ?? "";
            selectedBookLabel.Text = "Рух книги: " + title;
            int min = Convert.ToInt32(row.Cells["MinimumStock"].Value);
            minimumStock.Value = Math.Clamp(min, (int)minimumStock.Minimum, (int)minimumStock.Maximum);
            DataTable table = Database.Query(
                "SELECT sm.MovementId,sm.MovementDate,sm.QuantityChange, " +
                "CASE sm.MovementType WHEN 'RECEIPT' THEN 'Надходження' " +
                "WHEN 'SHIPMENT' THEN 'Відвантаження' ELSE 'Коригування' END AS Kind, " +
                "sm.PrintRunId,sm.OrderItemId,sm.Note " +
                "FROM stockmovements sm WHERE sm.BookId=@bookId " +
                "ORDER BY sm.MovementDate DESC,sm.MovementId DESC",
                new[] { new MySqlParameter("@bookId", id.Value) });
            movementsGrid.DataSource = table;
            foreach (var (column, label) in new Dictionary<string, string> {
                {"MovementId","Код руху"},{"MovementDate","Дата"},
                {"QuantityChange","Зміна, шт."},{"Kind","Тип операції"},
                {"PrintRunId","Тираж"},{"OrderItemId","Позиція замовлення"},
                {"Note","Примітка"} })
                if (movementsGrid.Columns.Contains(column)) movementsGrid.Columns[column].HeaderText = label;
            movementsGrid.ClearSelection();
        }
        catch (Exception ex) { MessageBox.Show("Помилка журналу складу: " + ex.Message); }
    }

    private void SaveAdjustment()
    {
        if (!Database.CanWrite) return;
        if (CurrentBookId is not long bookId) return;
        int change = Decimal.ToInt32(quantityChange.Value);
        if (change == 0) { MessageBox.Show("Вкажіть кількість зі знаком плюс або мінус."); return; }
        if (string.IsNullOrWhiteSpace(reason.Text))
        { MessageBox.Show("Вкажіть причину коригування або початковий залишок."); return; }
        if (MessageBox.Show($"Записати коригування {change:+#;-#;0} примірників?\n" +
            "Операція збережеться в історії й не може бути видалена.",
            "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            WarehouseService.Adjustment(bookId, change, reason.Text);
            reason.Clear();
            quantityChange.Value = 0;
            RefreshStock(bookId);
        }
        catch (Exception ex) { MessageBox.Show("Помилка коригування: " + ex.Message); }
    }

    private void SaveMinimum()
    {
        if (!Database.CanWrite) return;
        if (CurrentBookId is not long bookId) return;
        try
        {
            WarehouseService.SetMinimumStock(bookId, Decimal.ToInt32(minimumStock.Value));
            RefreshStock(bookId);
        }
        catch (Exception ex) { MessageBox.Show("Помилка мінімального запасу: " + ex.Message); }
    }
}
