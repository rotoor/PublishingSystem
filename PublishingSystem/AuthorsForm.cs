using MySql.Data.MySqlClient;

namespace PublishingSystem;

// Дві пов'язані таблиці: автори (основна) та книги обраного автора.
public partial class AuthorsForm : Form
{
    private readonly CrudController controller;
    private readonly CrudController authorBooks;
    private long currentAuthorId;
    private bool dataInitialized;

    public AuthorsForm()
    {
        InitializeComponent();
        controller = new CrudController(grid, saveButton, cancelButton, editItem, deleteItem,
            "authors", "AuthorId", "SELECT * FROM authors", "FullName",
            new EditorField[] {
                new("FullName", fullName, true), new("BirthDate", birthDate),
                new("Country", country), new("Email", email),
                new("Biography", biography)
            },
            new Dictionary<string, string> {
                {"AuthorId", "Код автора"}, {"FullName", "ПІБ автора"},
                {"BirthDate", "Дата народження"}, {"Country", "Країна"},
                {"Email", "E-mail"}, {"Biography", "Біографія"}
            });

        authorBooks = new CrudController(booksGrid, saveBookLinkButton, cancelBookLinkButton,
            bookLinkEditItem, bookLinkDeleteItem,
            "bookauthors", "BookAuthorId",
            "SELECT ba.BookAuthorId, ba.AuthorId, ba.BookId, b.Title, ba.AuthorRole, ba.RoyaltyShare " +
            "FROM bookauthors ba JOIN books b ON b.BookId=ba.BookId", "b.Title",
            new EditorField[] {
                new("BookId", authorBookSelect, true),
                new("AuthorRole", authorBookRole, true),
                new("RoyaltyShare", authorBookShare, true)
            },
            new Dictionary<string, string> {
                {"BookAuthorId", "Код зв’язку"}, {"AuthorId", "Код автора"},
                {"BookId", "Код книги"}, {"Title", "Книга"},
                {"AuthorRole", "Роль автора"}, {"RoyaltyShare", "Частка гонорару, %"}
            });
        authorBooks.Filter = () => new QueryFilter("ba.AuthorId=@authorId",
            new List<MySqlParameter> { new("@authorId", currentAuthorId) });
        authorBooks.FixedInsertValues = () => {
            if (currentAuthorId == 0)
                throw new InvalidOperationException("Спочатку виберіть автора у верхній таблиці.");
            return new Dictionary<string, object> { { "AuthorId", currentAuthorId } };
        };

        controller.SelectionChanged += (_, _) => OnAuthorSelectionChanged();
        Shown += (_, _) => { InitializeData(); dataInitialized = true; };
        Activated += (_, _) =>
        {
            if (dataInitialized && !controller.IsEditing && !authorBooks.IsEditing)
                controller.Reload(controller.SelectedId);
        };
    }

    private void InitializeData()
    {
        try
        {
            ComboLookup.Fill(authorBookSelect, "books", "BookId", "Title");
            controller.Filter = () => new QueryFilter("FullName LIKE @term",
                new List<MySqlParameter> {
                    new("@term", "%" + searchBox.Text.Trim() + "%") });
            searchBox.TextChanged += (_, _) => controller.Reload();
            controller.Clear();
            authorBooks.Clear();
            controller.Reload();
        }
        catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
    }

    private void OnAuthorSelectionChanged()
    {
        currentAuthorId = controller.SelectedId ?? 0;
        booksSectionLabel.Text = currentAuthorId == 0
            ? "Книги автора — виберіть автора у верхній таблиці"
            : "Книги автора: " + Convert.ToString(controller.SelectedValue("FullName"));

        authorBooks.Clear();
        bool hasAuthor = currentAuthorId != 0;
        booksGrid.Enabled = hasAuthor;
        saveBookLinkButton.Enabled = hasAuthor && Database.CanWrite;
        cancelBookLinkButton.Enabled = hasAuthor;
        if (hasAuthor) authorBooks.Reload();
        else booksGrid.DataSource = null;
    }
}
