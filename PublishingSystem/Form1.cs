using MySql.Data.MySqlClient;

namespace PublishingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ReportsMenu.Attach(звітиToolStripMenuItem);

            string connectionString = Database.ConnectionString;

            try
            {
                using var con = new MySqlConnection(connectionString);
                con.Open();

                MessageBox.Show("Підключення до MySQL успішне!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        private void авториToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("authors", () => new AuthorsForm());
        }

        private void покупціToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("customers", () => new CustomersForm());
        }

        private void книгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("books", () => new BooksForm());
        }

        private void замовленняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("orders", () => new OrdersForm());
        }

        private void тиражіToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("printruns", () => new PrintRunsForm());
        }

        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("stock", () => new StockForm());
        }

        private void вихідToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void жанриToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("genres", () => new GenresForm());
        }

        private void друкарніToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowManager.Open("printers", () => new PrintersForm());
        }
    }
}
