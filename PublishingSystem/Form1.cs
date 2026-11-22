using MySql.Data.MySqlClient;

namespace PublishingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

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
            using var form = new AuthorsForm();
            form.ShowDialog(this);
        }

        private void покупціToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new CustomersForm();
            form.ShowDialog(this);
        }

        private void книгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new BooksForm();
            form.ShowDialog(this);
        }

        private void замовленняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new OrdersForm();
            form.ShowDialog(this);
        }

        private void тиражіToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new PrintRunsForm();
            form.ShowDialog(this);
        }

        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new StockForm();
            form.ShowDialog(this);
        }

        private void вихідToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void жанриToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new GenresForm();
            form.ShowDialog(this);
        }

        private void друкарніToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new PrintersForm();
            form.ShowDialog(this);
        }
    }
}
