using MySql.Data.MySqlClient;

namespace PublishingSystem;
public partial class BooksForm : Form
{
    private readonly CrudController controller;
    public BooksForm(long? selectedBookId = null)
    {
        InitializeComponent();
        controller = new CrudController(grid,saveButton,cancelButton,editItem,deleteItem,
            "books", "BookId", "SELECT b.*, g.GenreName FROM books b JOIN genres g ON g.GenreId=b.GenreId", "b.Title",
            new EditorField[] {
            new EditorField("Title", title, true),
            new EditorField("GenreId", genre, true),
            new EditorField("CostPrice", costPrice, true),
            new EditorField("PublishYear", publishYear, true),
            new EditorField("ISBN", isbn, false),
            new EditorField("PageCount", pages, true),
            new EditorField("PlannedPrice", price, true),
            new EditorField("Annotation", annotation, false)
            }, new Dictionary<string,string> {
            { "BookId", "Код книги" },
            { "Title", "Назва книги" },
            { "GenreId", "Код жанру" },
            { "GenreName", "Жанр" },
            { "CostPrice", "Собівартість" },
            { "PublishYear", "Рік" },
            { "ISBN", "ISBN" },
            { "PageCount", "Сторінки" },
            { "PlannedPrice", "Ціна" },
            { "Annotation", "Анотація" }
            });
        relatedAuthorsItem.Click += (_,_) => ShowAuthors();
        relatedRunsItem.Click += (_,_) => ShowRuns();
        Shown += (_,_) =>
        {
            try
            {
            ComboLookup.Fill(genre, "genres", "GenreId", "GenreName");
                ComboLookup.Fill(genreFilter, "genres", "GenreId", "GenreName");
                if (genreFilter.DataSource is System.Data.DataTable genreTable)
                {
                    var allRow = genreTable.NewRow();
                    allRow["GenreId"] = 0L;
                    allRow["GenreName"] = "Усі жанри";
                    genreTable.Rows.InsertAt(allRow, 0);
                    genreFilter.SelectedIndex = 0;
                }
                controller.Filter = () => {
                    var parts = new List<string>();
                    var args = new List<MySqlParameter>();
                    if (genreFilter.SelectedIndex > 0) {
                        parts.Add("b.GenreId=@genreId");
                        args.Add(new MySqlParameter("@genreId", genreFilter.SelectedValue));
                    }
                    if (selectedBookId.HasValue) {
                        parts.Add("b.BookId=@bookId");
                        args.Add(new MySqlParameter("@bookId", selectedBookId.Value));
                    }
                    if (authorsOnly.Checked) parts.Add("EXISTS (SELECT 1 FROM bookauthors ba WHERE ba.BookId=b.BookId)");
                    if (!string.IsNullOrWhiteSpace(searchBox.Text)) {
                        parts.Add("b.Title LIKE @term");
                        args.Add(new MySqlParameter("@term", "%" + searchBox.Text.Trim() + "%"));
                    }
                    return new QueryFilter(string.Join(" AND ", parts), args);
                };
                authorsOnly.CheckedChanged += (_,_) => controller.Reload();
                genreFilter.SelectionChangeCommitted += (_,_) => controller.Reload();
                searchBox.TextChanged += (_,_) => controller.Reload();
                controller.Clear();
                controller.Reload();
            }
            catch(Exception ex) { MessageBox.Show("Помилка підключення: " + ex.Message); }
        };
    }

    private void ShowAuthors()
    {
        if (controller.SelectedId is not long id) return;
        using var form = new BookAuthorsForm(id);
        form.ShowDialog(this);
        controller.Reload(id);
    }

    private void ShowRuns()
    {
        if (controller.SelectedId is not long id) return;
        using var form = new PrintRunsForm(id);
        form.ShowDialog(this);
    }
}
