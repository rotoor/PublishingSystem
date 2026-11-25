using MySql.Data.MySqlClient;

namespace PublishingSystem;

// Дві пов'язані таблиці: книги (основна) та авторство обраної книги (підпорядкована).
public partial class BooksForm : Form
{
    private readonly CrudController controller;
    private readonly CrudController bookAuthors;
    private readonly long? selectedBookId;
    private long currentBookId;
    private bool dataInitialized;

    public BooksForm(long? selectedBookId = null)
    {
        InitializeComponent();
        this.selectedBookId = selectedBookId;

        // CRUD книг (збережено з попереднього проєкту).
        controller = new CrudController(grid, saveButton, cancelButton, editItem, deleteItem,
            "books", "BookId",
            "SELECT b.*, g.GenreName, v.StockOnHand, v.Reserved, v.Available, v.StockStatus " +
            "FROM books b JOIN genres g ON g.GenreId=b.GenreId " +
            "JOIN vw_bookstock v ON v.BookId=b.BookId", "b.Title",
            new EditorField[] {
                new("Title", title, true), new("GenreId", genre, true),
                new("CostPrice", costPrice, true), new("PublishYear", publishYear, true),
                new("ISBN", isbn), new("PageCount", pages, true),
                new("PlannedPrice", price, true), new("Annotation", annotation)
            },
            new Dictionary<string, string> {
                {"BookId", "Код книги"}, {"Title", "Назва книги"},
                {"MinimumStock", "Мін. запас"},
                {"GenreId", "Код жанру"}, {"GenreName", "Жанр"},
                {"CostPrice", "Собівартість"}, {"PublishYear", "Рік"},
                {"ISBN", "ISBN"}, {"PageCount", "Сторінки"},
                {"PlannedPrice", "Ціна"}, {"Annotation", "Анотація"},
                {"StockOnHand", "На складі"}, {"Reserved", "Резерв"},
                {"Available", "Доступно"}, {"StockStatus", "Склад"}
            });

        // CRUD bookauthors: друга таблиця з ПІБ авторів книги.
        bookAuthors = new CrudController(authorsGrid, saveAuthorLinkButton, cancelAuthorLinkButton,
            authorLinkEditItem, authorLinkDeleteItem,
            "bookauthors", "BookAuthorId",
            "SELECT ba.BookAuthorId, ba.BookId, ba.AuthorId, a.FullName, ba.AuthorRole, ba.RoyaltyShare " +
            "FROM bookauthors ba JOIN authors a ON a.AuthorId=ba.AuthorId", "a.FullName",
            new EditorField[] {
                new("AuthorId", bookAuthorSelect, true),
                new("AuthorRole", bookAuthorRole, true),
                new("RoyaltyShare", bookAuthorShare, true)
            },
            new Dictionary<string, string> {
                {"BookAuthorId", "Код зв’язку"}, {"BookId", "Код книги"},
                {"AuthorId", "Код автора"}, {"FullName", "Автор"},
                {"AuthorRole", "Роль автора"}, {"RoyaltyShare", "Частка гонорару, %"}
            });
        bookAuthors.Filter = () => new QueryFilter("ba.BookId=@bookId",
            new List<MySqlParameter> { new("@bookId", currentBookId) });
        bookAuthors.FixedInsertValues = () => {
            if (currentBookId == 0)
                throw new InvalidOperationException("Спочатку виберіть книгу у верхній таблиці.");
            return new Dictionary<string, object> { { "BookId", currentBookId } };
        };

        controller.SelectionChanged += (_, _) => OnBookSelectionChanged();
        relatedAuthorsItem.Click += (_, _) => authorsGrid.Focus();
        relatedRunsItem.Click += (_, _) => ShowRuns();
        Shown += (_, _) => { InitializeData(); dataInitialized = true; };
        Activated += (_, _) =>
        {
            // Після повернення з тиражів або замовлень оновлюємо залишки.
            // Не чіпаємо дані, якщо користувач зараз редагує запис.
            if (dataInitialized && !controller.IsEditing && !bookAuthors.IsEditing)
                controller.Reload(controller.SelectedId);
        };
    }

    private void InitializeData()
    {
        try
        {
            ComboLookup.Fill(genre, "genres", "GenreId", "GenreName");
            ComboLookup.Fill(genreFilter, "genres", "GenreId", "GenreName");
            ComboLookup.Fill(bookAuthorSelect, "authors", "AuthorId", "FullName");
            if (genreFilter.DataSource is System.Data.DataTable genreTable)
            {
                var allRow = genreTable.NewRow();
                allRow["GenreId"] = 0L;
                allRow["GenreName"] = "Усі жанри";
                genreTable.Rows.InsertAt(allRow, 0);
                genreFilter.SelectedIndex = 0;
            }

            controller.Filter = () =>
            {
                var parts = new List<string>();
                var args = new List<MySqlParameter>();
                if (genreFilter.SelectedIndex > 0)
                {
                    parts.Add("b.GenreId=@genreId");
                    args.Add(new MySqlParameter("@genreId", genreFilter.SelectedValue));
                }
                if (selectedBookId.HasValue)
                {
                    parts.Add("b.BookId=@bookId");
                    args.Add(new MySqlParameter("@bookId", selectedBookId.Value));
                }
                if (authorsOnly.Checked)
                    parts.Add("EXISTS (SELECT 1 FROM bookauthors ba WHERE ba.BookId=b.BookId)");
                if (!string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    parts.Add("b.Title LIKE @term");
                    args.Add(new MySqlParameter("@term", "%" + searchBox.Text.Trim() + "%"));
                }
                return new QueryFilter(string.Join(" AND ", parts), args);
            };

            authorsOnly.CheckedChanged += (_, _) => controller.Reload();
            genreFilter.SelectionChangeCommitted += (_, _) => controller.Reload();
            searchBox.TextChanged += (_, _) => controller.Reload();
            controller.Clear();
            bookAuthors.Clear();
            controller.Reload();
        }
        catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
    }

    private void OnBookSelectionChanged()
    {
        currentBookId = controller.SelectedId ?? 0;
        authorsSectionLabel.Text = currentBookId == 0
            ? "Автори книги — виберіть книгу у верхній таблиці"
            : "Автори книги: " + Convert.ToString(controller.SelectedValue("Title"));

        bookAuthors.Clear();
        bool hasBook = currentBookId != 0;
        authorsGrid.Enabled = hasBook;
        saveAuthorLinkButton.Enabled = hasBook && Database.CanWrite;
        cancelAuthorLinkButton.Enabled = hasBook;
        if (hasBook) bookAuthors.Reload();
        else authorsGrid.DataSource = null;
    }

    private void ShowRuns()
    {
        if (controller.SelectedId is not long id) return;
        WindowManager.Open("printruns:book:" + id, () => new PrintRunsForm(id));
        // Список книг оновлюється при повторній активації цього вікна.
    }
}
