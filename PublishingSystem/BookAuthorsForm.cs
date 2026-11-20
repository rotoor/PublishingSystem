using MySql.Data.MySqlClient;

namespace PublishingSystem;
public partial class BookAuthorsForm : Form
{
    private readonly CrudController controller;
    private readonly long bookId;
    public BookAuthorsForm(long bookId)
    {
        InitializeComponent();
        this.bookId = bookId;
        Text = "Автори книги №" + bookId;
        controller = new CrudController(grid,saveButton,cancelButton,editItem,deleteItem,
            "bookauthors", "BookAuthorId", "SELECT ba.*, a.FullName FROM bookauthors ba JOIN authors a ON a.AuthorId=ba.AuthorId", "a.FullName",
            new EditorField[] {
            new EditorField("AuthorId", author, true),
            new EditorField("AuthorRole", role, true),
            new EditorField("RoyaltyShare", share, true)
            }, new Dictionary<string,string> {
            { "BookAuthorId", "Код зв’язку" },
            { "BookId", "Код книги" },
            { "AuthorId", "Код автора" },
            { "AuthorRole", "Роль" },
            { "RoyaltyShare", "Частка гонорару, %" },
            { "FullName", "Автор" }
            });
        Shown += (_,_) =>
        {
            try
            {
            ComboLookup.Fill(author, "authors", "AuthorId", "FullName");
                controller.Filter = () => new QueryFilter("ba.BookId=@bookId",
                    new List<MySqlParameter> {new MySqlParameter("@bookId", bookId)});
                controller.FixedInsertValues = () => new Dictionary<string, object> { { "BookId", bookId } };
                controller.Clear();
                controller.Reload();
            }
            catch(Exception ex) { MessageBox.Show("Помилка підключення: " + ex.Message); }
        };
    }
}
