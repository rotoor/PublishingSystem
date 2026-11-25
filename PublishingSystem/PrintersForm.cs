using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PublishingSystem
{
    public partial class PrintersForm : Form
    {
        private static string ConnectionString => Database.ConnectionString;

        // Вимога п.9 та п.21 методички.
        private bool insert_mode;
        private bool dataInitialized;

        public PrintersForm()
        {
            InitializeComponent();
            Activated += (_, _) =>
            {
                if (dataInitialized && insert_mode) LoadData();
            };
        }

        private void PrintersForm_Shown(object? sender, EventArgs e)
        {
            insert_mode = true;
            LoadData();
            LoadContactPeople();
            searchBox.TextChanged += (_, _) => LoadData();
            dataInitialized = true;
        }

        private void LoadData()
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                using var adapter = new MySqlDataAdapter(
                    "SELECT * FROM printers WHERE PrinterName LIKE @term ORDER BY PrinterName;", connection);
                adapter.SelectCommand.Parameters.AddWithValue("@term", "%" + searchBox.Text.Trim() + "%");
                var ds = new DataSet();
                adapter.Fill(ds, "printers");
                dataGridView1.DataSource = ds;
                dataGridView1.DataMember = "printers";

                dataGridView1.Columns["PrinterId"].HeaderText = "Код друкарні";
                dataGridView1.Columns["PrinterName"].HeaderText = "Назва друкарні";
                dataGridView1.Columns["Address"].HeaderText = "Адреса";
                dataGridView1.Columns["ContactPhone"].HeaderText = "Телефон";
                dataGridView1.Columns["Email"].HeaderText = "E-mail";
                dataGridView1.Columns["ContactPerson"].HeaderText = "Контактна особа";
                dataGridView1.Columns[0].Width = 150;
                dataGridView1.Columns[1].Width = 300;
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }

        // У БД немає поля «Тип», як у прикладі з місцями проживання.
        // ComboBox використовує наявне поле ContactPerson; можна також ввести нове ім'я.
        private void LoadContactPeople()
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();
                using var cmd = new MySqlCommand(
                    "SELECT DISTINCT ContactPerson FROM printers " +
                    "WHERE ContactPerson IS NOT NULL AND ContactPerson <> '' " +
                    "ORDER BY ContactPerson;", connection);
                using var reader = cmd.ExecuteReader();
                comboBox1.Items.Clear();
                while (reader.Read())
                    comboBox1.Items.Add(reader.GetString(0));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження списку: " + ex.Message);
            }
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (!Database.CanWrite) return;
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Заповніть назву та адресу друкарні.");
                return;
            }

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                string query = insert_mode
                    ? "INSERT INTO printers (PrinterName, Address, ContactPhone, Email, ContactPerson) " +
                      "VALUES (@name, @address, @phone, @email, @person);"
                    : "UPDATE printers SET PrinterName = @name, Address = @address, " +
                      "ContactPhone = @phone, Email = @email, ContactPerson = @person " +
                      "WHERE PrinterId = @id;";

                using var cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@address", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@phone",
                    string.IsNullOrWhiteSpace(textBox4.Text)
                        ? DBNull.Value : (object)textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@email",
                    string.IsNullOrWhiteSpace(textBox5.Text)
                        ? DBNull.Value : (object)textBox5.Text.Trim());
                cmd.Parameters.AddWithValue("@person",
                    string.IsNullOrWhiteSpace(comboBox1.Text)
                        ? DBNull.Value : (object)comboBox1.Text.Trim());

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
                LoadContactPeople();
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
            textBox1.Text = Convert.ToString(row.Cells["PrinterId"].Value);
            textBox2.Text = Convert.ToString(row.Cells["PrinterName"].Value);
            textBox3.Text = Convert.ToString(row.Cells["Address"].Value);
            textBox4.Text = Convert.ToString(row.Cells["ContactPhone"].Value);
            textBox5.Text = Convert.ToString(row.Cells["Email"].Value);
            comboBox1.Text = Convert.ToString(row.Cells["ContactPerson"].Value) ?? "";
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
                    "DELETE FROM printers WHERE PrinterId = @id;", connection);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

                LoadData();
                ClearFields();
                LoadContactPeople();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Видалення неможливе. Можливо, існують пов'язані тиражі. " +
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
            textBox5.Clear();
            comboBox1.Text = "";
            insert_mode = true;
        }

        private bool TryGetCurrentId(out uint id)
        {
            id = 0;
            var row = dataGridView1.CurrentRow;
            return row != null && !row.IsNewRow &&
                   uint.TryParse(Convert.ToString(row.Cells["PrinterId"].Value), out id);
        }

        private void SelectRowById(long id)
        {
            dataGridView1.ClearSelection();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow &&
                    long.TryParse(Convert.ToString(row.Cells["PrinterId"].Value), out long rowId) &&
                    rowId == id)
                {
                    dataGridView1.CurrentCell = row.Cells["PrinterId"];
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
