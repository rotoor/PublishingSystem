using MySql.Data.MySqlClient;

namespace PublishingSystem;
public partial class PrintRunsForm : Form
{
    private readonly CrudController controller;
    private bool dataInitialized;
    public PrintRunsForm(long? selectedBookId = null)
    {
        InitializeComponent();
        controller = new CrudController(grid,saveButton,cancelButton,editItem,deleteItem,
            "printruns", "PrintRunId", "SELECT pr.*, b.Title, p.PrinterName FROM printruns pr JOIN books b ON b.BookId=pr.BookId JOIN printers p ON p.PrinterId=pr.PrinterId", "pr.OrderDate DESC, pr.PrintRunId DESC",
            new EditorField[] {
            new EditorField("BookId", book, true),
            new EditorField("PrinterId", printer, true),
            new EditorField("OrderDate", orderDate, true),
            new EditorField("ReceiveDate", receiveDate, false),
            new EditorField("CopiesCount", copies, true),
            new EditorField("UnitCost", unitCost, true)
            }, new Dictionary<string,string> {
            { "PrintRunId", "Код тиражу" },
            { "BookId", "Код книги" },
            { "PrinterId", "Код друкарні" },
            { "OrderDate", "Замовлено" },
            { "ReceiveDate", "Отримано" },
            { "CopiesCount", "Примірники" },
            { "UnitCost", "Собівартість" },
            { "Title", "Книга" },
            { "PrinterName", "Друкарня" }
            });
        controller.CustomSave = WarehouseService.SavePrintRun;
        controller.CustomDelete = WarehouseService.DeletePrintRun;
        Shown += (_,_) =>
        {
            try
            {
            ComboLookup.Fill(book, "books", "BookId", "Title");
            ComboLookup.Fill(printer, "printers", "PrinterId", "PrinterName");
                controller.Filter = () => {
                    var clauses = new List<string>();
                    var args = new List<MySqlParameter>();
                    if (selectedBookId.HasValue) { clauses.Add("pr.BookId=@bookId"); args.Add(new MySqlParameter("@bookId", selectedBookId.Value)); }
                    if (!string.IsNullOrWhiteSpace(searchBox.Text)) { clauses.Add("(b.Title LIKE @term OR p.PrinterName LIKE @term)"); args.Add(new MySqlParameter("@term", "%" + searchBox.Text.Trim() + "%")); }
                    return new QueryFilter(string.Join(" AND ", clauses), args);
                };
                searchBox.TextChanged += (_,_) => controller.Reload();
                controller.Clear();
                if (selectedBookId.HasValue)
                {
                    book.SelectedValue = selectedBookId.Value;
                    book.Enabled = false;
                    controller.FixedInsertValues = () => new Dictionary<string, object> { { "BookId", selectedBookId.Value } };
                    saveButton.Click += (_,_) => book.SelectedValue = selectedBookId.Value;
                    cancelButton.Click += (_,_) => book.SelectedValue = selectedBookId.Value;
                }
                controller.Reload();
                dataInitialized = true;
            }
            catch(Exception ex) { MessageBox.Show("Помилка підключення: " + ex.Message); }
        };
        Activated += (_, _) =>
        {
            if (dataInitialized && !controller.IsEditing)
                controller.Reload(controller.SelectedId);
        };
    }
}
