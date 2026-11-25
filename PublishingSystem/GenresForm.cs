using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PublishingSystem
{
    public partial class GenresForm : Form
    {
        private static string ConnectionString => Database.ConnectionString;

        // Вимога п.9 методички: true = додавання; false = редагування.
        private bool insert_mode;
        private bool dataInitialized;

        public GenresForm()
        {
            InitializeComponent();
            Activated += (_, _) =>
            {
                if (dataInitialized && insert_mode) LoadData();
            };
        }

        private void GenresForm_Shown(object? sender, EventArgs e)
        {
            insert_mode = true;
            LoadData();
            searchBox.TextChanged += (_, _) => LoadData();
            dataInitialized = true;
        }

        private void LoadData()
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var adapter = new MySqlDataAdapter(
                    "SELECT * FROM genres WHERE GenreName LIKE @term ORDER BY GenreName;", connection);
                adapter.SelectCommand.Parameters.AddWithValue("@term", "%" + searchBox.Text.Trim() + "%");
                var ds = new DataSet();
                adapter.Fill(ds, "genres");
                dataGridView1.DataSource = ds;
                dataGridView1.DataMember = "genres";

                dataGridView1.Columns["GenreId"].HeaderText = "Код жанру";
                dataGridView1.Columns["GenreName"].HeaderText = "Назва жанру";
                dataGridView1.Columns["AgeRestriction"].HeaderText = "Вікове обмеження";
                dataGridView1.Columns["Description"].HeaderText = "Опис";
                dataGridView1.Columns[0].Width = 150;
                dataGridView1.Columns[1].Width = 300;
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (!Database.CanWrite) return;
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Вкажіть назву жанру.");
                textBox2.Focus();
                return;
            }

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                string query = insert_mode
                    ? "INSERT INTO genres (GenreName, AgeRestriction, Description) " +
                      "VALUES (@name, @age, @description);"
                    : "UPDATE genres SET GenreName = @name, AgeRestriction = @age, " +
                      "Description = @description WHERE GenreId = @id;";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@age",
                    string.IsNullOrWhiteSpace(textBox3.Text)
                        ? DBNull.Value : (object)textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@description",
                    string.IsNullOrWhiteSpace(textBox4.Text)
                        ? DBNull.Value : (object)textBox4.Text.Trim());

                if (!insert_mode)
                {
                    if (!uint.TryParse(textBox1.Text, out uint id))
                        return;
                    cmd.Parameters.AddWithValue("@id", id);
                }

                cmd.ExecuteNonQuery();
                long savedId = insert_mode ? cmd.LastInsertedId : long.Parse(textBox1.Text);

                LoadData();
                ClearFields();
                SelectRowById(savedId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message);
            }
        }

        private void редагуватиToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!Database.CanWrite) return;
            if (!TryGetCurrentId(out _))
                return;

            var row = dataGridView1.CurrentRow!;
            textBox1.Text = Convert.ToString(row.Cells["GenreId"].Value);
            textBox2.Text = Convert.ToString(row.Cells["GenreName"].Value);
            textBox3.Text = Convert.ToString(row.Cells["AgeRestriction"].Value);
            textBox4.Text = Convert.ToString(row.Cells["Description"].Value);
            dataGridView1.Enabled = false;
            insert_mode = false;
        }

        private void dataGridView1_DoubleClick(object? sender, EventArgs e)
        {
            редагуватиToolStripMenuItem_Click(sender, e);
        }

        private void видалитиToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!Database.CanWrite) return;
            if (!TryGetCurrentId(out uint id))
                return;

            var result = MessageBox.Show("Ви впевнені, що хочете видалити запис?",
                "Видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result != DialogResult.Yes)
                return;

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();
                using var cmd = new MySqlCommand(
                    "DELETE FROM genres WHERE GenreId = @id;", connection);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Видалення неможливе. Можливо, існують пов'язані книги. " +
                    ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            dataGridView1.Enabled = true;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            insert_mode = true;
        }

        private bool TryGetCurrentId(out uint id)
        {
            id = 0;
            var row = dataGridView1.CurrentRow;
            return row != null && !row.IsNewRow &&
                   uint.TryParse(Convert.ToString(row.Cells["GenreId"].Value), out id);
        }

        private void SelectRowById(long id)
        {
            dataGridView1.ClearSelection();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow &&
                    long.TryParse(Convert.ToString(row.Cells["GenreId"].Value), out long rowId) &&
                    rowId == id)
                {
                    dataGridView1.CurrentCell = row.Cells["GenreId"];
                    row.Selected = true;
                    break;
                }
            }
        }

        private void dataGridView1_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 &&
                !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                int column = e.ColumnIndex >= 0 ? e.ColumnIndex : 0;
                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[column];
            }
        }
    }
}
