namespace PublishingSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager designerResources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            mainTitleLabel = new Label();
            mainSubtitleLabel = new Label();
            toolStrip1 = new ToolStrip();
            quickBooks = new ToolStripButton();
            quickAuthors = new ToolStripButton();
            quickCustomers = new ToolStripButton();
            quickOrders = new ToolStripButton();
            quickRuns = new ToolStripButton();
            quickStock = new ToolStripButton();
            quickReports = new ToolStripDropDownButton();
            quickReportSpec = new ToolStripMenuItem();
            quickReportBooks = new ToolStripMenuItem();
            quickReportPrinters = new ToolStripMenuItem();
            quickReportCustomers = new ToolStripMenuItem();
            quickReportStock = new ToolStripMenuItem();
            quickLogin = new ToolStripButton();
            menuStrip1 = new MenuStrip();
            довідникиToolStripMenuItem = new ToolStripMenuItem();
            жанриToolStripMenuItem = new ToolStripMenuItem();
            друкарніToolStripMenuItem = new ToolStripMenuItem();
            авториToolStripMenuItem = new ToolStripMenuItem();
            покупціToolStripMenuItem = new ToolStripMenuItem();
            книгиToolStripMenuItem = new ToolStripMenuItem();
            тиражіToolStripMenuItem = new ToolStripMenuItem();
            складToolStripMenuItem = new ToolStripMenuItem();
            замовленняToolStripMenuItem = new ToolStripMenuItem();
            звітиToolStripMenuItem = new ToolStripMenuItem();
            reportSpecMenuItem = new ToolStripMenuItem();
            reportsSeparator = new ToolStripSeparator();
            reportTopBooksMenuItem = new ToolStripMenuItem();
            reportTopPrintersMenuItem = new ToolStripMenuItem();
            reportTopCustomersMenuItem = new ToolStripMenuItem();
            reportStockMenuItem = new ToolStripMenuItem();
            системаToolStripMenuItem = new ToolStripMenuItem();
            вхідToolStripMenuItem = new ToolStripMenuItem();
            проПрограмуToolStripMenuItem = new ToolStripMenuItem();
            вихідToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { довідникиToolStripMenuItem, книгиToolStripMenuItem, замовленняToolStripMenuItem, тиражіToolStripMenuItem, складToolStripMenuItem, звітиToolStripMenuItem, системаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1120, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // довідникиToolStripMenuItem
            // 
            довідникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { жанриToolStripMenuItem, друкарніToolStripMenuItem, авториToolStripMenuItem, покупціToolStripMenuItem });
            довідникиToolStripMenuItem.Name = "довідникиToolStripMenuItem";
            довідникиToolStripMenuItem.Image = (Image?)designerResources.GetObject("довідникиToolStripMenuItem.Image");
            довідникиToolStripMenuItem.Size = new Size(76, 20);
            довідникиToolStripMenuItem.Text = "Довідники";
            // 
            // жанриToolStripMenuItem
            // 
            жанриToolStripMenuItem.Name = "жанриToolStripMenuItem";
            жанриToolStripMenuItem.Image = (Image?)designerResources.GetObject("жанриToolStripMenuItem.Image");
            жанриToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.G;
            жанриToolStripMenuItem.Size = new Size(180, 22);
            жанриToolStripMenuItem.Text = "Жанри";
            жанриToolStripMenuItem.Click += жанриToolStripMenuItem_Click;
            // 
            // друкарніToolStripMenuItem
            // 
            друкарніToolStripMenuItem.Name = "друкарніToolStripMenuItem";
            друкарніToolStripMenuItem.Image = (Image?)designerResources.GetObject("друкарніToolStripMenuItem.Image");
            друкарніToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            друкарніToolStripMenuItem.Size = new Size(180, 22);
            друкарніToolStripMenuItem.Text = "Друкарні";
            друкарніToolStripMenuItem.Click += друкарніToolStripMenuItem_Click;
            // 
            // авториToolStripMenuItem
            // 
            авториToolStripMenuItem.Name = "авториToolStripMenuItem";
            авториToolStripMenuItem.Image = (Image?)designerResources.GetObject("авториToolStripMenuItem.Image");
            авториToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            авториToolStripMenuItem.Size = new Size(180, 22);
            авториToolStripMenuItem.Text = "Автори";
            авториToolStripMenuItem.Click += авториToolStripMenuItem_Click;
            // 
            // покупціToolStripMenuItem
            //
            покупціToolStripMenuItem.Name = "покупціToolStripMenuItem";
            покупціToolStripMenuItem.Image = (Image?)designerResources.GetObject("покупціToolStripMenuItem.Image");
            покупціToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.U;
            покупціToolStripMenuItem.Text = "Покупці";
            покупціToolStripMenuItem.Click += покупціToolStripMenuItem_Click;
            // 
            // книгиToolStripMenuItem
            // 
            книгиToolStripMenuItem.Name = "книгиToolStripMenuItem";
            книгиToolStripMenuItem.Image = (Image?)designerResources.GetObject("книгиToolStripMenuItem.Image");
            книгиToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.B;
            книгиToolStripMenuItem.Size = new Size(52, 20);
            книгиToolStripMenuItem.Text = "Книги";
            книгиToolStripMenuItem.Click += книгиToolStripMenuItem_Click;
            // 
            // тиражіToolStripMenuItem
            //
            тиражіToolStripMenuItem.Name = "тиражіToolStripMenuItem";
            тиражіToolStripMenuItem.Image = (Image?)designerResources.GetObject("тиражіToolStripMenuItem.Image");
            тиражіToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.T;
            тиражіToolStripMenuItem.Text = "Тиражі";
            тиражіToolStripMenuItem.Click += тиражіToolStripMenuItem_Click;
            // 
            // складToolStripMenuItem
            //
            складToolStripMenuItem.Name = "складToolStripMenuItem";
            складToolStripMenuItem.Image = (Image?)designerResources.GetObject("складToolStripMenuItem.Image");
            складToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.K;
            складToolStripMenuItem.Text = "Склад";
            складToolStripMenuItem.Click += складToolStripMenuItem_Click;
            //
            // замовленняToolStripMenuItem
            // 
            замовленняToolStripMenuItem.Name = "замовленняToolStripMenuItem";
            замовленняToolStripMenuItem.Image = (Image?)designerResources.GetObject("замовленняToolStripMenuItem.Image");
            замовленняToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            замовленняToolStripMenuItem.Size = new Size(87, 20);
            замовленняToolStripMenuItem.Text = "Замовлення";
            замовленняToolStripMenuItem.Click += замовленняToolStripMenuItem_Click;
            // 
            // звітиToolStripMenuItem
            // 
            звітиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                reportSpecMenuItem, reportsSeparator, reportTopBooksMenuItem,
                reportTopPrintersMenuItem, reportTopCustomersMenuItem, reportStockMenuItem
            });
            reportSpecMenuItem.Name = "reportSpecMenuItem";
            reportSpecMenuItem.Text = "Специфікація замовлення (Word)";
            reportSpecMenuItem.Image = (Image?)designerResources.GetObject("reportSpecMenuItem.Image");
            reportsSeparator.Name = "reportsSeparator";
            reportTopBooksMenuItem.Name = "reportTopBooksMenuItem";
            reportTopBooksMenuItem.Text = "Рейтинг продажів книг (Excel)";
            reportTopBooksMenuItem.Image = (Image?)designerResources.GetObject("reportTopBooksMenuItem.Image");
            reportTopPrintersMenuItem.Name = "reportTopPrintersMenuItem";
            reportTopPrintersMenuItem.Text = "Рейтинг друкарень (Excel)";
            reportTopPrintersMenuItem.Image = (Image?)designerResources.GetObject("reportTopPrintersMenuItem.Image");
            reportTopCustomersMenuItem.Name = "reportTopCustomersMenuItem";
            reportTopCustomersMenuItem.Text = "Рейтинг замовників (Excel)";
            reportTopCustomersMenuItem.Image = (Image?)designerResources.GetObject("reportTopCustomersMenuItem.Image");
            reportStockMenuItem.Name = "reportStockMenuItem";
            reportStockMenuItem.Text = "Залишки книг на складі (Excel)";
            reportStockMenuItem.Image = (Image?)designerResources.GetObject("reportStockMenuItem.Image");
            звітиToolStripMenuItem.Name = "звітиToolStripMenuItem";
            звітиToolStripMenuItem.Image = (Image?)designerResources.GetObject("звітиToolStripMenuItem.Image");
            звітиToolStripMenuItem.Size = new Size(47, 20);
            звітиToolStripMenuItem.Text = "Звіти";
            // 
            // системаToolStripMenuItem
            // 
            системаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { вхідToolStripMenuItem, проПрограмуToolStripMenuItem, вихідToolStripMenuItem });
            системаToolStripMenuItem.Name = "системаToolStripMenuItem";
            системаToolStripMenuItem.Image = (Image?)designerResources.GetObject("системаToolStripMenuItem.Image");
            системаToolStripMenuItem.Size = new Size(66, 20);
            системаToolStripMenuItem.Text = "Система";
            // 
            // вхідToolStripMenuItem
            // 
            вхідToolStripMenuItem.Name = "вхідToolStripMenuItem";
            вхідToolStripMenuItem.Image = (Image?)designerResources.GetObject("вхідToolStripMenuItem.Image");
            вхідToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            вхідToolStripMenuItem.Size = new Size(154, 22);
            вхідToolStripMenuItem.Text = "Вхід";
            // 
            // проПрограмуToolStripMenuItem
            // 
            проПрограмуToolStripMenuItem.Name = "проПрограмуToolStripMenuItem";
            проПрограмуToolStripMenuItem.Image = (Image?)designerResources.GetObject("проПрограмуToolStripMenuItem.Image");
            проПрограмуToolStripMenuItem.ShortcutKeys = Keys.F1;
            проПрограмуToolStripMenuItem.Size = new Size(154, 22);
            проПрограмуToolStripMenuItem.Text = "Про програму";
            // 
            // вихідToolStripMenuItem
            // 
            вихідToolStripMenuItem.Name = "вихідToolStripMenuItem";
            вихідToolStripMenuItem.Image = (Image?)designerResources.GetObject("вихідToolStripMenuItem.Image");
            вихідToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Q;
            вихідToolStripMenuItem.Size = new Size(154, 22);
            вихідToolStripMenuItem.Text = "Вихід";
            вихідToolStripMenuItem.Click += вихідToolStripMenuItem_Click;
            // 
            // Form1
            // 
            // Постійні елементи головного екрану видно в конструкторі.
            mainTitleLabel.Name = "mainTitleLabel";
            mainTitleLabel.Text = "ІНФОРМАЦІЙНА СИСТЕМА\nВИДАВНИЦТВА";
            mainTitleLabel.Location = new Point(192, 130);
            mainTitleLabel.Size = new Size(850, 117);
            mainTitleLabel.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            mainTitleLabel.ForeColor = Color.FromArgb(38, 79, 123);
            mainTitleLabel.BackColor = Color.Transparent;
            mainSubtitleLabel.Name = "mainSubtitleLabel";
            mainSubtitleLabel.Text = "Книги  •  замовлення  •  тиражі  •  склад  •  звіти";
            mainSubtitleLabel.Location = new Point(196, 256);
            mainSubtitleLabel.AutoSize = true;
            mainSubtitleLabel.Font = new Font("Segoe UI", 12F);
            mainSubtitleLabel.ForeColor = Color.FromArgb(70, 108, 144);
            mainSubtitleLabel.BackColor = Color.Transparent;
            // Панель швидкого доступу збоку: усі кнопки доступні у звичайному та розгорнутому вікні.
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Dock = DockStyle.Left;
            toolStrip1.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.AutoSize = false;
            toolStrip1.Width = 126;
            toolStrip1.Visible = true;
            toolStrip1.Padding = new Padding(3, 9, 3, 3);
            toolStrip1.BackColor = Color.FromArgb(218, 235, 249);
            toolStrip1.ImageScalingSize = new Size(26, 26);
            toolStrip1.RenderMode = ToolStripRenderMode.System;
            quickBooks.Name = "quickBooks";
            quickBooks.Text = "Книги";
            quickBooks.ToolTipText = "Книги";
            quickBooks.Image = (Image?)designerResources.GetObject("quickBooks.Image");
            quickBooks.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickBooks.TextImageRelation = TextImageRelation.ImageAboveText;
            quickBooks.AutoSize = false;
            quickBooks.Size = new Size(117, 55);
            quickAuthors.Name = "quickAuthors";
            quickAuthors.Text = "Автори";
            quickAuthors.ToolTipText = "Автори";
            quickAuthors.Image = (Image?)designerResources.GetObject("quickAuthors.Image");
            quickAuthors.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickAuthors.TextImageRelation = TextImageRelation.ImageAboveText;
            quickAuthors.AutoSize = false;
            quickAuthors.Size = new Size(117, 55);
            quickCustomers.Name = "quickCustomers";
            quickCustomers.Text = "Покупці";
            quickCustomers.ToolTipText = "Покупці";
            quickCustomers.Image = (Image?)designerResources.GetObject("quickCustomers.Image");
            quickCustomers.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickCustomers.TextImageRelation = TextImageRelation.ImageAboveText;
            quickCustomers.AutoSize = false;
            quickCustomers.Size = new Size(117, 55);
            quickOrders.Name = "quickOrders";
            quickOrders.Text = "Замовлення";
            quickOrders.ToolTipText = "Замовлення";
            quickOrders.Image = (Image?)designerResources.GetObject("quickOrders.Image");
            quickOrders.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickOrders.TextImageRelation = TextImageRelation.ImageAboveText;
            quickOrders.AutoSize = false;
            quickOrders.Size = new Size(117, 55);
            quickRuns.Name = "quickRuns";
            quickRuns.Text = "Тиражі";
            quickRuns.ToolTipText = "Тиражі";
            quickRuns.Image = (Image?)designerResources.GetObject("quickRuns.Image");
            quickRuns.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickRuns.TextImageRelation = TextImageRelation.ImageAboveText;
            quickRuns.AutoSize = false;
            quickRuns.Size = new Size(117, 55);
            quickStock.Name = "quickStock";
            quickStock.Text = "Склад";
            quickStock.ToolTipText = "Склад";
            quickStock.Image = (Image?)designerResources.GetObject("quickStock.Image");
            quickStock.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickStock.TextImageRelation = TextImageRelation.ImageAboveText;
            quickStock.AutoSize = false;
            quickStock.Size = new Size(117, 55);
            // Власний список звітів ToolStripDropDownButton, незалежний від верхнього меню.
            quickReports.DropDownItems.AddRange(new ToolStripItem[] {
                quickReportSpec, quickReportBooks, quickReportPrinters,
                quickReportCustomers, quickReportStock });
            quickReportSpec.Name = "quickReportSpec";
            quickReportSpec.Text = "Специфікація замовлення (Word)";
            quickReportSpec.Image = (Image?)designerResources.GetObject("reportSpecMenuItem.Image");
            quickReportBooks.Name = "quickReportBooks";
            quickReportBooks.Text = "Рейтинг продажів книг (Excel)";
            quickReportBooks.Image = (Image?)designerResources.GetObject("reportTopBooksMenuItem.Image");
            quickReportPrinters.Name = "quickReportPrinters";
            quickReportPrinters.Text = "Рейтинг друкарень (Excel)";
            quickReportPrinters.Image = (Image?)designerResources.GetObject("reportTopPrintersMenuItem.Image");
            quickReportCustomers.Name = "quickReportCustomers";
            quickReportCustomers.Text = "Рейтинг замовників (Excel)";
            quickReportCustomers.Image = (Image?)designerResources.GetObject("reportTopCustomersMenuItem.Image");
            quickReportStock.Name = "quickReportStock";
            quickReportStock.Text = "Залишки книг на складі (Excel)";
            quickReportStock.Image = (Image?)designerResources.GetObject("reportStockMenuItem.Image");
            quickReports.Name = "quickReports";
            quickReports.Text = "Звіти";
            quickReports.ToolTipText = "Звіти";
            quickReports.Image = (Image?)designerResources.GetObject("quickReports.Image");
            quickReports.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickReports.TextImageRelation = TextImageRelation.ImageAboveText;
            quickReports.AutoSize = false;
            quickReports.Size = new Size(117, 55);
            quickLogin.Name = "quickLogin";
            quickLogin.Text = "Вхід";
            quickLogin.ToolTipText = "Змінити користувача";
            quickLogin.Image = (Image?)designerResources.GetObject("quickLogin.Image");
            quickLogin.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            quickLogin.TextImageRelation = TextImageRelation.ImageAboveText;
            quickLogin.AutoSize = false;
            quickLogin.Size = new Size(117, 55);
            toolStrip1.Items.AddRange(new ToolStripItem[] {
quickBooks, quickAuthors, quickCustomers, quickOrders, quickRuns, quickStock, quickReports, quickLogin });
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 244, 252);
            BackgroundImage = (Image?)designerResources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            Icon = (Icon?)designerResources.GetObject("$this.Icon");
            ClientSize = new Size(1120, 680);
            MinimumSize = new Size(760, 540);
            FormBorderStyle = FormBorderStyle.Sizable;
            Controls.Add(mainTitleLabel);
            Controls.Add(mainSubtitleLabel);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MaximizeBox = true;
            MinimizeBox = true;
            Name = "Form1";
            Text = "Інформаційна система видавництва";
            WindowState = FormWindowState.Maximized;
            toolStrip1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label mainTitleLabel;
        private Label mainSubtitleLabel;
        private ToolStrip toolStrip1;
        private ToolStripButton quickBooks;
        private ToolStripButton quickAuthors;
        private ToolStripButton quickCustomers;
        private ToolStripButton quickOrders;
        private ToolStripButton quickRuns;
        private ToolStripButton quickStock;
        private ToolStripDropDownButton quickReports;
        private ToolStripMenuItem quickReportSpec;
        private ToolStripMenuItem quickReportBooks;
        private ToolStripMenuItem quickReportPrinters;
        private ToolStripMenuItem quickReportCustomers;
        private ToolStripMenuItem quickReportStock;
        private ToolStripButton quickLogin;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem довідникиToolStripMenuItem;
        private ToolStripMenuItem жанриToolStripMenuItem;
        private ToolStripMenuItem друкарніToolStripMenuItem;
        private ToolStripMenuItem авториToolStripMenuItem;
        private ToolStripMenuItem покупціToolStripMenuItem;
        private ToolStripMenuItem книгиToolStripMenuItem;
        private ToolStripMenuItem тиражіToolStripMenuItem;
        private ToolStripMenuItem складToolStripMenuItem;
        private ToolStripMenuItem замовленняToolStripMenuItem;
        private ToolStripMenuItem звітиToolStripMenuItem;
        private ToolStripMenuItem reportSpecMenuItem;
        private ToolStripSeparator reportsSeparator;
        private ToolStripMenuItem reportTopBooksMenuItem;
        private ToolStripMenuItem reportTopPrintersMenuItem;
        private ToolStripMenuItem reportTopCustomersMenuItem;
        private ToolStripMenuItem reportStockMenuItem;
        private ToolStripMenuItem системаToolStripMenuItem;
        private ToolStripMenuItem вхідToolStripMenuItem;
        private ToolStripMenuItem проПрограмуToolStripMenuItem;
        private ToolStripMenuItem вихідToolStripMenuItem;
    }
}
