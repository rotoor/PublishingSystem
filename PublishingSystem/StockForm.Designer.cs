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

    private Panel designerBanner = null!;
    private PictureBox designerBannerIcon = null!;
    private Label designerBannerTitle = null!;

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager iconResources = new System.ComponentModel.ComponentResourceManager(typeof(StockForm));
        designerBanner = new Panel();
        designerBannerIcon = new PictureBox();
        designerBannerTitle = new Label();
        booksGrid = new DataGridView();
        booksGrid.EnableHeadersVisualStyles = false;
        booksGrid.BackgroundColor = Color.White;
        booksGrid.GridColor = Color.FromArgb(204, 220, 235);
        movementsGrid = new DataGridView();
        movementsGrid.EnableHeadersVisualStyles = false;
        movementsGrid.BackgroundColor = Color.White;
        movementsGrid.GridColor = Color.FromArgb(204, 220, 235);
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
        BackColor = Color.FromArgb(234, 244, 252);
        ClientSize = new Size(1100, 835);
        MinimumSize = new Size(950, 740);
        Name = "StockForm";
        StartPosition = FormStartPosition.CenterParent;
        Icon = (Icon?)iconResources.GetObject("$this.Icon");
            Text = "Склад видавництва — залишки та рух книг";

        booksGrid.Name = "booksGrid";
        booksGrid.Location = new Point(25, 80);
        booksGrid.Size = new Size(1045, 275);
        booksGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        booksGrid.ReadOnly = true;
        booksGrid.AllowUserToAddRows = false;
        booksGrid.AllowUserToDeleteRows = false;
        booksGrid.MultiSelect = false;
        booksGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        booksGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        booksGrid.EnableHeadersVisualStyles = false;
        booksGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(187, 216, 239);
        booksGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        selectedBookLabel.Name = "selectedBookLabel";
        selectedBookLabel.Text = "Оберіть книгу у верхній таблиці";
        selectedBookLabel.Font = new Font("Microsoft Sans Serif", 9.5F, FontStyle.Bold);
        selectedBookLabel.Location = new Point(25, 374);
        selectedBookLabel.Size = new Size(900, 24);
        selectedBookLabel.ForeColor = Color.FromArgb(34, 67, 104);

        movementsGrid.Name = "movementsGrid";
        movementsGrid.Location = new Point(25, 406);
        movementsGrid.Size = new Size(1045, 220);
        movementsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        movementsGrid.ReadOnly = true;
        movementsGrid.AllowUserToAddRows = false;
        movementsGrid.AllowUserToDeleteRows = false;
        movementsGrid.MultiSelect = false;
        movementsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        movementsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        movementsGrid.EnableHeadersVisualStyles = false;
        movementsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(187, 216, 239);
        movementsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        adjustmentLabel.Name = "adjustmentLabel";
        adjustmentLabel.Text = "Коригування (+/-):";
        adjustmentLabel.Location = new Point(25, 654);
        adjustmentLabel.Size = new Size(140, 23);
        adjustmentLabel.ForeColor = Color.FromArgb(34, 67, 104);
        adjustmentLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        quantityChange.Name = "quantityChange";
        quantityChange.Location = new Point(170, 649);
        quantityChange.Size = new Size(130, 25);
        quantityChange.Minimum = -10000000;
        quantityChange.Maximum = 10000000;
        quantityChange.Value = 0;

        reasonLabel.Name = "reasonLabel";
        reasonLabel.Text = "Причина:";
        reasonLabel.Location = new Point(318, 654);
        reasonLabel.Size = new Size(75, 23);
        reasonLabel.ForeColor = Color.FromArgb(34, 67, 104);
        reasonLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        reason.Name = "reason";
        reason.Location = new Point(399, 649);
        reason.Size = new Size(360, 25);
        reason.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        reason.PlaceholderText = "Наприклад: початкова інвентаризація";
        reason.MaxLength = 500;

        saveAdjustmentButton.Name = "saveAdjustmentButton";
        saveAdjustmentButton.Text = "Записати рух";
        saveAdjustmentButton.Location = new Point(775, 647);
        saveAdjustmentButton.Size = new Size(140, 29);
        saveAdjustmentButton.Enabled = false;

        minimumLabel.Name = "minimumLabel";
        minimumLabel.Text = "Мінімальний запас:";
        minimumLabel.Location = new Point(25, 700);
        minimumLabel.Size = new Size(145, 23);
        minimumLabel.ForeColor = Color.FromArgb(34, 67, 104);
        minimumLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);

        minimumStock.Name = "minimumStock";
        minimumStock.Location = new Point(170, 695);
        minimumStock.Size = new Size(130, 25);
        minimumStock.Minimum = 0;
        minimumStock.Maximum = 10000000;

        saveMinimumButton.Name = "saveMinimumButton";
        saveMinimumButton.Text = "Зберегти мінімум";
        saveMinimumButton.Location = new Point(318, 693);
        saveMinimumButton.Size = new Size(160, 29);
        saveMinimumButton.Enabled = false;

        refreshButton.Name = "refreshButton";
        refreshButton.Text = "Оновити склад";
        refreshButton.Location = new Point(495, 693);
        refreshButton.Size = new Size(150, 29);

        noticeLabel.Name = "noticeLabel";
        noticeLabel.Text = "Надходження книг реєструється після отримання тиражу. Відвантаження — після виконання замовлення. " +
            "Від’ємні історичні залишки потребують інвентаризації.";
        noticeLabel.ForeColor = Color.FromArgb(34, 67, 104);
        noticeLabel.Location = new Point(25, 750);
        noticeLabel.Size = new Size(1040, 44);
        noticeLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

                Controls.Add(booksGrid);
        Controls.Add(selectedBookLabel);
        Controls.Add(movementsGrid);
        Controls.Add(adjustmentLabel);
        Controls.Add(quantityChange);
        Controls.Add(reasonLabel);
        Controls.Add(reason);
        Controls.Add(saveAdjustmentButton);
        Controls.Add(minimumLabel);
        Controls.Add(minimumStock);
        Controls.Add(saveMinimumButton);
        Controls.Add(refreshButton);
        Controls.Add(noticeLabel);
        ((System.ComponentModel.ISupportInitialize)booksGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)movementsGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)quantityChange).EndInit();
        ((System.ComponentModel.ISupportInitialize)minimumStock).EndInit();
        // Постійний заголовок: видно у конструкторі Visual Studio та під час запуску.
        designerBanner.Name = "designerBanner";
        designerBanner.BackColor = Color.FromArgb(213, 232, 247);
        designerBanner.Location = new Point(0, 0);
        designerBanner.Size = new Size(1100, 55);
        designerBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        designerBannerIcon.Name = "designerBannerIcon";
        designerBannerIcon.Image = (Image?)iconResources.GetObject("designerBannerIcon.Image");
        designerBannerIcon.Location = new Point(25, 7);
        designerBannerIcon.Size = new Size(40, 40);
        designerBannerIcon.SizeMode = PictureBoxSizeMode.Zoom;
        designerBannerTitle.Name = "designerBannerTitle";
        designerBannerTitle.Text = "Складський облік";
        designerBannerTitle.Location = new Point(80, 8);
        designerBannerTitle.Size = new Size(990, 42);
        designerBannerTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        designerBannerTitle.AutoEllipsis = true;
        designerBannerTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        designerBannerTitle.ForeColor = Color.FromArgb(34, 67, 104);
        designerBannerTitle.BackColor = Color.Transparent;
        designerBanner.Controls.Add(designerBannerIcon);
        designerBanner.Controls.Add(designerBannerTitle);
        Controls.Add(designerBanner);
        ResumeLayout(false);
        PerformLayout();
    }
}
