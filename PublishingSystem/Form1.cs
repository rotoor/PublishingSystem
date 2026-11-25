namespace PublishingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ReportsMenu.Attach(reportSpecMenuItem, reportTopBooksMenuItem,
                reportTopPrintersMenuItem, reportTopCustomersMenuItem, reportStockMenuItem);
            UiTheme.ApplyMain(this, menuStrip1);
            ConfigureMenu();
            ConfigureToolBar();
            UpdateCurrentUser();
            Resize += (_, _) => PositionUserLabel();
        }

        private void PositionUserLabel()
        {
            // Підпис користувача не перекриває ліву панель інструментів.
            currentUserLabel.Location = new Point(toolStrip1.Right + 18,
                Math.Max(menuStrip1.Bottom + 12,
                    ClientSize.Height - currentUserLabel.Height - 18));
        }

        private readonly Label currentUserLabel = new()
        {
            AutoSize = true,
            BackColor = Color.FromArgb(227, 240, 251),
            ForeColor = Color.FromArgb(36, 70, 104),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Padding = new Padding(12, 7, 12, 7),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };

        private void UpdateCurrentUser()
        {
            currentUserLabel.Text = $"Обліковий запис: {Database.CurrentUser}   |   " +
                (Database.CanWrite ? "Повний доступ" : "Лише перегляд");
            if (!Controls.Contains(currentUserLabel)) Controls.Add(currentUserLabel);
            PositionUserLabel();
            currentUserLabel.BringToFront();
            Text = "Інформаційна система видавництва — " + Database.CurrentUser;
        }

        private void ConfigureMenu()
        {
            // Іконки меню й гарячі клавіші задані у Form1.Designer.cs та
            // вбудовані у Form1.resx, тому їх видно і в конструкторі.
            вхідToolStripMenuItem.Text = "Змінити користувача...";
            проПрограмуToolStripMenuItem.Text = "Про програму";
            вхідToolStripMenuItem.Click += ChangeUser;
            проПрограмуToolStripMenuItem.Click += (_, _) => new AboutForm().ShowDialog(this);
        }

        private void ConfigureToolBar()
        {
            // Панель та кнопки вже створені в Designer, тому там теж видно іконки.
            quickBooks.Click += (_, _) => книгиToolStripMenuItem.PerformClick();
            quickAuthors.Click += (_, _) => авториToolStripMenuItem.PerformClick();
            quickCustomers.Click += (_, _) => покупціToolStripMenuItem.PerformClick();
            quickOrders.Click += (_, _) => замовленняToolStripMenuItem.PerformClick();
            quickRuns.Click += (_, _) => тиражіToolStripMenuItem.PerformClick();
            quickStock.Click += (_, _) => складToolStripMenuItem.PerformClick();
            // Пункти бічної кнопки «Звіти» одразу запускають потрібний звіт.
            // Не відкриваємо меню у верхній частині вікна.
            quickReportSpec.Click += (_, _) => reportSpecMenuItem.PerformClick();
            quickReportBooks.Click += (_, _) => reportTopBooksMenuItem.PerformClick();
            quickReportPrinters.Click += (_, _) => reportTopPrintersMenuItem.PerformClick();
            quickReportCustomers.Click += (_, _) => reportTopCustomersMenuItem.PerformClick();
            quickReportStock.Click += (_, _) => reportStockMenuItem.PerformClick();
            quickLogin.Click += ChangeUser;
        }

        private void ChangeUser(object? sender, EventArgs e)
        {
            using var form = new LoginForm();
            // При зміні користувача модальне вікно має власника (головну форму).
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.CenterParent;
            if (form.ShowDialog(this) != DialogResult.OK || form.Session is null) return;
            WindowManager.CloseAll();
            Database.Activate(form.Session);
            UpdateCurrentUser();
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
