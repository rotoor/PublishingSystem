using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace PublishingSystem;

internal sealed record EditorField(string Column, Control Input, bool Required = false);
internal sealed record QueryFilter(string Sql, List<MySqlParameter> Parameters);

// Спільна логіка CRUD. Форми залишаються звичайними WinForms із *.Designer.cs.
internal sealed class CrudController
{
    private readonly DataGridView grid;
    private readonly Button save;
    private readonly Button cancel;
    private readonly string tableName;
    private readonly string idColumn;
    private readonly string selectSql;
    private readonly string orderBy;
    private readonly EditorField[] fields;
    private readonly Dictionary<string, string> headers;
    private bool insertMode = true;
    private bool loading;
    private long editingId;

    public bool IsEditing => !insertMode;

    public Func<QueryFilter>? Filter { get; set; }
    public Func<Dictionary<string, object>>? FixedInsertValues { get; set; }
    public Action? AfterSave { get; set; }
    // Необов’язкові бізнес-операції замінюють звичайний SQL (склад, замовлення, тиражі).
    public Func<Dictionary<string, object>, long?, long>? CustomSave { get; set; }
    public Action<long>? CustomDelete { get; set; }
    public event EventHandler? SelectionChanged;

    public CrudController(DataGridView grid, Button save, Button cancel,
        ToolStripMenuItem edit, ToolStripMenuItem delete,
        string tableName, string idColumn, string selectSql, string orderBy,
        EditorField[] fields, Dictionary<string, string> headers)
    {
        this.grid = grid;
        this.save = save;
        this.cancel = cancel;
        this.tableName = tableName;
        this.idColumn = idColumn;
        this.selectSql = selectSql;
        this.orderBy = orderBy;
        this.fields = fields;
        this.headers = headers;
        save.Click += (_, _) => Save();
        cancel.Click += (_, _) => Clear();
        edit.Click += (_, _) => BeginEdit();
        delete.Click += (_, _) => Delete();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) BeginEdit(); };
        grid.CellMouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
        };
        grid.SelectionChanged += (_, _) => { if (!loading) SelectionChanged?.Invoke(this, EventArgs.Empty); };
        if (!Database.CanWrite)
        {
            save.Enabled = false;
            edit.Enabled = false;
            delete.Enabled = false;
        }
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
    }

    public long? SelectedId
    {
        get
        {
            if (grid.CurrentRow == null || grid.CurrentRow.IsNewRow) return null;
            var value = grid.CurrentRow.Cells[idColumn].Value;
            return value == null || value == DBNull.Value ? null : Convert.ToInt64(value);
        }
    }

    public object? SelectedValue(string column)
    {
        return grid.CurrentRow?.Cells[column].Value;
    }

    public void Reload(long? selectId = null)
    {
        try
        {
            var filter = Filter?.Invoke() ?? new QueryFilter("", new List<MySqlParameter>());
            string sql = selectSql + (string.IsNullOrWhiteSpace(filter.Sql) ? "" : " WHERE " + filter.Sql) + " ORDER BY " + orderBy;
            var data = Database.Query(sql, filter.Parameters);
            loading = true;
            try
            {
                grid.DataSource = data;
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (headers.TryGetValue(col.Name, out string? header)) col.HeaderText = header;
                }
                grid.ClearSelection();
                if (grid.Rows.Count > 0)
                {
                    var found = 0;
                    if (selectId.HasValue)
                    {
                        foreach (DataGridViewRow row in grid.Rows)
                        {
                            if (Convert.ToInt64(row.Cells[idColumn].Value) == selectId.Value)
                            { found = row.Index; break; }
                        }
                    }
                    grid.CurrentCell = grid.Rows[found].Cells[0];
                    grid.Rows[found].Selected = true;
                }
            }
            finally { loading = false; }
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
    }

    public void Clear()
    {
        insertMode = true;
        editingId = 0;
        grid.Enabled = true;
        foreach (var field in fields)
        {
            switch (field.Input)
            {
                case TextBox box: box.Clear(); break;
                case ComboBox cb:
                    if (cb.DataSource != null) cb.SelectedIndex = -1;
                    else cb.Text = "";
                    break;
                case NumericUpDown num: num.Value = num.Minimum; break;
                case DateTimePicker dt:
                    dt.Value = DateTime.Today;
                    if (dt.ShowCheckBox) dt.Checked = false;
                    break;
                case CheckBox check: check.Checked = false; break;
            }
        }
    }

    public void BeginEdit()
    {
        if (!Database.CanWrite) return;
        var row = grid.CurrentRow;
        if (row == null || row.IsNewRow || SelectedId == null) return;
        editingId = SelectedId.Value;
        foreach (var field in fields)
        {
            object? value = row.Cells[field.Column].Value;
            if (value == DBNull.Value) value = null;
            switch (field.Input)
            {
                case TextBox tb: tb.Text = Convert.ToString(value) ?? ""; break;
                case ComboBox cb:
                    if (cb.DataSource != null) cb.SelectedValue = value == null ? -1L : Convert.ToInt64(value);
                    else cb.Text = Convert.ToString(value) ?? "";
                    break;
                case NumericUpDown num:
                    decimal val = value == null ? num.Minimum : Convert.ToDecimal(value);
                    num.Value = Math.Clamp(val, num.Minimum, num.Maximum);
                    break;
                case DateTimePicker dt:
                    if (value == null && dt.ShowCheckBox) dt.Checked = false;
                    else if (value != null) { dt.Value = Convert.ToDateTime(value); if (dt.ShowCheckBox) dt.Checked = true; }
                    break;
                case CheckBox check:
                    check.Checked = value != null &&
                        (value is byte[] b ? b.Length > 0 && b[0] != 0 : Convert.ToInt32(value) != 0);
                    break;
            }
        }
        grid.Enabled = false;
        insertMode = false;
    }

    private object GetValue(EditorField field)
    {
        object value = field.Input switch
        {
            TextBox tb => tb.Text.Trim(),
            ComboBox cb when cb.DataSource != null =>
                cb.SelectedIndex < 0 ? "" : cb.SelectedValue ?? "",
            ComboBox cb => cb.Text.Trim(),
            NumericUpDown num => num.Value,
            DateTimePicker dt when dt.ShowCheckBox && !dt.Checked => DBNull.Value,
            DateTimePicker dt => dt.Value,
            CheckBox cb => cb.Checked ? 1 : 0,
            _ => throw new InvalidOperationException("Невідомий елемент вводу")
        };
        if (value is string str && string.IsNullOrWhiteSpace(str))
        {
            if (field.Required) throw new ArgumentException("Заповніть поле: " + field.Column);
            return DBNull.Value;
        }
        return value;
    }

    private void Save()
    {
        if (!Database.CanWrite) return;
        try
        {
            var values = new Dictionary<string, object>();
            foreach (var field in fields) values.Add(field.Column, GetValue(field));
            if (insertMode && FixedInsertValues != null)
            {
                foreach (var (name, value) in FixedInsertValues()) values[name] = value;
            }
            if (values.Count == 0) return;
            var parameters = values.Select((kv, i) => new MySqlParameter("@p" + i, kv.Value)).ToList();
            long savedId;
            if (CustomSave != null)
            {
                savedId = CustomSave(values, insertMode ? null : editingId);
            }
            else if (insertMode)
            {
                string columns = string.Join(", ", values.Keys.Select(k => "`" + k + "`"));
                string tokens = string.Join(", ", values.Keys.Select((_, i) => "@p" + i));
                savedId = Database.Execute($"INSERT INTO `{tableName}` ({columns}) VALUES ({tokens})", parameters);
            }
            else
            {
                string updates = string.Join(", ", values.Keys.Select((k, i) => "`" + k + "`=@p" + i));
                parameters.Add(new MySqlParameter("@key", editingId));
                Database.Execute($"UPDATE `{tableName}` SET {updates} WHERE `{idColumn}`=@key", parameters);
                savedId = editingId;
            }
            Clear();
            Reload(savedId);
            AfterSave?.Invoke();
        }
        catch (Exception ex) { MessageBox.Show("Помилка збереження: " + ex.Message); }
    }

    private void Delete()
    {
        if (!Database.CanWrite) return;
        if (SelectedId is not long id) return;
        if (MessageBox.Show("Видалити вибраний запис?", "Видалення",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            if (CustomDelete != null) CustomDelete(id);
            else Database.Execute($"DELETE FROM `{tableName}` WHERE `{idColumn}`=@id",
                new[] { new MySqlParameter("@id", id) });
            Clear();
            Reload();
            AfterSave?.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Видалення неможливе. Можливо, існують пов'язані записи.\n" + ex.Message);
        }
    }
}

internal static class ComboLookup
{
    public static void Fill(ComboBox cb, string table, string key, string display)
    {
        var data = Database.Query($"SELECT CAST(`{key}` AS SIGNED) AS `{key}`, `{display}` FROM `{table}` ORDER BY `{display}`");
        cb.DisplayMember = display;
        cb.ValueMember = key;
        cb.DataSource = data;
        cb.SelectedIndex = -1;
    }
}
