using MySql.Data.MySqlClient;

namespace PublishingSystem;
public partial class CustomersForm : Form
{
    private readonly CrudController controller;
    private bool dataInitialized;
    public CustomersForm()
    {
        InitializeComponent();
        controller = new CrudController(grid,saveButton,cancelButton,editItem,deleteItem,
            "customers", "CustomerId", "SELECT CustomerId, CustomerName, CustomerType, Phone, Email, RegistrationDate, CAST(IsActive AS UNSIGNED) AS IsActive FROM customers", "CustomerName",
            new EditorField[] {
            new EditorField("CustomerName", customerName, true),
            new EditorField("CustomerType", customerType, true),
            new EditorField("Phone", phone, false),
            new EditorField("Email", email, false),
            new EditorField("RegistrationDate", registrationDate, true),
            new EditorField("IsActive", isActive, false)
            }, new Dictionary<string,string> {
            { "CustomerId", "Код покупця" },
            { "CustomerName", "Покупець" },
            { "CustomerType", "Тип" },
            { "Phone", "Телефон" },
            { "Email", "E-mail" },
            { "RegistrationDate", "Дата реєстрації" },
            { "IsActive", "Активний" }
            });
        Shown += (_,_) =>
        {
            try
            {
                // Довідник без зовнішніх ключів.
                customerType.Items.AddRange(new object[] { "Книгарня", "Бібліотека", "Фізична особа", "Інтернет-магазин" });
                controller.Filter = () => new QueryFilter("CustomerName LIKE @term",
                    new List<MySqlParameter> {new MySqlParameter("@term", "%" + searchBox.Text.Trim() + "%")});
                searchBox.TextChanged += (_,_) => controller.Reload();
                controller.Clear();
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
