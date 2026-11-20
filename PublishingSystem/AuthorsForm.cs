using MySql.Data.MySqlClient;

namespace PublishingSystem;
public partial class AuthorsForm : Form
{
    private readonly CrudController controller;
    public AuthorsForm()
    {
        InitializeComponent();
        controller = new CrudController(grid,saveButton,cancelButton,editItem,deleteItem,
            "authors", "AuthorId", "SELECT * FROM authors", "FullName",
            new EditorField[] {
            new EditorField("FullName", fullName, true),
            new EditorField("BirthDate", birthDate, false),
            new EditorField("Country", country, false),
            new EditorField("Email", email, false),
            new EditorField("Biography", biography, false)
            }, new Dictionary<string,string> {
            { "AuthorId", "Код автора" },
            { "FullName", "ПІБ автора" },
            { "BirthDate", "Дата народження" },
            { "Country", "Країна" },
            { "Email", "E-mail" },
            { "Biography", "Біографія" }
            });
        Shown += (_,_) =>
        {
            try
            {
                // Довідник без зовнішніх ключів.
                controller.Filter = () =>
                    new QueryFilter("FullName LIKE @term", new List<MySqlParameter> {
                        new MySqlParameter("@term", "%" + searchBox.Text.Trim() + "%") });
                searchBox.TextChanged += (_,_) => controller.Reload();
                controller.Clear();
                controller.Reload();
            }
            catch(Exception ex) { MessageBox.Show("Помилка підключення: " + ex.Message); }
        };
    }
}
