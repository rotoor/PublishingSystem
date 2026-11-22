namespace PublishingSystem;

partial class StockForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView booksGrid = null!;
    private DataGridView movementsGrid = null!;
    private Label selectedBookLabel = null!;
    private Label adjustmentLabel = null!;
    private Label reasonLabel = null!;
    private Label minimumLabel = null!;
    private Label noticeLabel = null!;
    private NumericUpDown quantityChange = null!;
    private NumericUpDown minimumStock = null!;
    private TextBox reason = null!;
    private Button saveAdjustmentButton = null!;
    private Button saveMinimumButton = null!;
    private Button refreshButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        booksGrid = new DataGridView();
        movementsGrid = new DataGridView();
        selectedBookLabel = new Label();
        adjustmentLabel = new Label();
        reasonLabel = new Label();
        minimumLabel = new Label();
        noticeLabel = new Label();
        quantityChange = new NumericUpDown();
        minimumStock = new NumericUpDown();
        reason = new TextBox();
        saveAdjustmentButton = new Button();
        saveMinimumButton = new Button();
        refreshButton = new Button();
        ((System.ComponentModel.ISupportInitialize)booksGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)movementsGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)quantityChange).BeginInit();
        ((System.ComponentModel.ISupportInitialize)minimumStock).BeginInit();
        SuspendLayout();

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.GrayText;
        ClientSize = new Size(1100, 780);
        MinimumSize = new Size(950, 740);
        Name = "StockForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Склад видавництва — залишки та рух книг";

        booksGrid.Name = "booksGrid";
        booksGrid.Location = new Point(25, 25);
        booksGrid.Size = new Size(1045, 275);
        booksGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        booksGrid.ReadOnly = true;
        booksGrid.AllowUserToAddRows = false;
        booksGrid.AllowUserToDeleteRows = false;
        booksGrid.MultiSelect = false;
        booksGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        booksGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        booksGrid.EnableHeadersVisualStyles = false;
        booksGrid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ActiveCaption;
        booksGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        selectedBookLabel.Name = "selectedBookLabel";
        selectedBookLabel.Text = "Оберіть книгу у верхній таблиці";
        selectedBookLabel.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Bold);
        selectedBookLabel.Location = new Point(25, 319);
        selectedBookLabel.Size = new Size(900, 24);
        selectedBookLabel.ForeColor = Color.White;

        movementsGrid.Name = "movementsGrid";
        movementsGrid.Location = new Point(25, 351);
        movementsGrid.Size = new Size(1045, 220);
        movementsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        movementsGrid.ReadOnly = true;
        movementsGrid.AllowUserToAddRows = false;
        movementsGrid.AllowUserToDeleteRows = false;
        movementsGrid.MultiSelect = false;
        movementsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        movementsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        movementsGrid.EnableHeadersVisualStyles = false;
        movementsGrid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ActiveCaption;
        movementsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        adjustmentLabel.Name = "adjustmentLabel";
        adjustmentLabel.Text = "Коригування (+/-):";
        adjustmentLabel.Location = new Point(25, 599);
        adjustmentLabel.Size = new Size(140, 23);
        adjustmentLabel.ForeColor = Color.White;
        adjustmentLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        quantityChange.Name = "quantityChange";
        quantityChange.Location = new Point(170, 594);
        quantityChange.Size = new Size(130, 25);
        quantityChange.Minimum = -10000000;
        quantityChange.Maximum = 10000000;
        quantityChange.Value = 0;

        reasonLabel.Name = "reasonLabel";
        reasonLabel.Text = "Причина:";
        reasonLabel.Location = new Point(318, 599);
        reasonLabel.Size = new Size(75, 23);
        reasonLabel.ForeColor = Color.White;
        reasonLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        reason.Name = "reason";
        reason.Location = new Point(399, 594);
        reason.Size = new Size(360, 25);
        reason.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        reason.PlaceholderText = "Наприклад: початкова інвентаризація";
        reason.MaxLength = 500;

        saveAdjustmentButton.Name = "saveAdjustmentButton";
        saveAdjustmentButton.Text = "Записати рух";
        saveAdjustmentButton.Location = new Point(775, 592);
        saveAdjustmentButton.Size = new Size(140, 29);
        saveAdjustmentButton.Enabled = false;

        minimumLabel.Name = "minimumLabel";
        minimumLabel.Text = "Мінімальний запас:";
        minimumLabel.Location = new Point(25, 645);
        minimumLabel.Size = new Size(145, 23);
        minimumLabel.ForeColor = Color.White;
        minimumLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        minimumStock.Name = "minimumStock";
        minimumStock.Location = new Point(170, 640);
        minimumStock.Size = new Size(130, 25);
        minimumStock.Minimum = 0;
        minimumStock.Maximum = 10000000;

        saveMinimumButton.Name = "saveMinimumButton";
        saveMinimumButton.Text = "Зберегти мінімум";
        saveMinimumButton.Location = new Point(318, 638);
        saveMinimumButton.Size = new Size(160, 29);
        saveMinimumButton.Enabled = false;

        refreshButton.Name = "refreshButton";
        refreshButton.Text = "Оновити склад";
        refreshButton.Location = new Point(495, 638);
        refreshButton.Size = new Size(150, 29);

        noticeLabel.Name = "noticeLabel";
        noticeLabel.Text = "Поступлення реєструються після отримання тиражу. Відвантаження — після виконання замовлення. " +
            "Від’ємні історичні залишки потребують інвентаризації.";
        noticeLabel.ForeColor = Color.White;
        noticeLabel.Location = new Point(25, 695);
        noticeLabel.Size = new Size(1040, 44);
        noticeLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

        Controls.AddRange(new Control[] { booksGrid,selectedBookLabel,movementsGrid,
            adjustmentLabel,quantityChange,reasonLabel,reason,saveAdjustmentButton,
            minimumLabel,minimumStock,saveMinimumButton,refreshButton,noticeLabel });
        ((System.ComponentModel.ISupportInitialize)booksGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)movementsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)quantityChange).EndInit();
        ((System.ComponentModel.ISupportInitialize)minimumStock).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
