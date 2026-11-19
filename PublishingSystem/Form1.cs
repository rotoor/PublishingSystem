using MySql.Data.MySqlClient;

namespace PublishingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string connectionString = "Server=localhost;Port=3306;Database=publishing_radchuk;Uid=root;Pwd=;";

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
