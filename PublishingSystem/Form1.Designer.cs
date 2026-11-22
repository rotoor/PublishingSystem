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
            системаToolStripMenuItem = new ToolStripMenuItem();
            вхідToolStripMenuItem = new ToolStripMenuItem();
            проПрограмуToolStripMenuItem = new ToolStripMenuItem();
            вихідToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { довідникиToolStripMenuItem, книгиToolStripMenuItem, замовленняToolStripMenuItem, тиражіToolStripMenuItem, складToolStripMenuItem, звітиToolStripMenuItem, системаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // довідникиToolStripMenuItem
            // 
            довідникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { жанриToolStripMenuItem, друкарніToolStripMenuItem, авториToolStripMenuItem, покупціToolStripMenuItem });
            довідникиToolStripMenuItem.Name = "довідникиToolStripMenuItem";
            довідникиToolStripMenuItem.Size = new Size(76, 20);
            довідникиToolStripMenuItem.Text = "Довідники";
            // 
            // жанриToolStripMenuItem
            // 
            жанриToolStripMenuItem.Name = "жанриToolStripMenuItem";
            жанриToolStripMenuItem.Size = new Size(180, 22);
            жанриToolStripMenuItem.Text = "Жанри";
            жанриToolStripMenuItem.Click += жанриToolStripMenuItem_Click;
            // 
            // друкарніToolStripMenuItem
            // 
            друкарніToolStripMenuItem.Name = "друкарніToolStripMenuItem";
            друкарніToolStripMenuItem.Size = new Size(180, 22);
            друкарніToolStripMenuItem.Text = "Друкарні";
            друкарніToolStripMenuItem.Click += друкарніToolStripMenuItem_Click;
            // 
            // авториToolStripMenuItem
            // 
            авториToolStripMenuItem.Name = "авториToolStripMenuItem";
            авториToolStripMenuItem.Size = new Size(180, 22);
            авториToolStripMenuItem.Text = "Автори";
            авториToolStripMenuItem.Click += авториToolStripMenuItem_Click;
            // 
            // покупціToolStripMenuItem
            //
            покупціToolStripMenuItem.Name = "покупціToolStripMenuItem";
            покупціToolStripMenuItem.Text = "Покупці";
            покупціToolStripMenuItem.Click += покупціToolStripMenuItem_Click;
            // 
            // книгиToolStripMenuItem
            // 
            книгиToolStripMenuItem.Name = "книгиToolStripMenuItem";
            книгиToolStripMenuItem.Size = new Size(52, 20);
            книгиToolStripMenuItem.Text = "Книги";
            книгиToolStripMenuItem.Click += книгиToolStripMenuItem_Click;
            // 
            // тиражіToolStripMenuItem
            //
            тиражіToolStripMenuItem.Name = "тиражіToolStripMenuItem";
            тиражіToolStripMenuItem.Text = "Тиражі";
            тиражіToolStripMenuItem.Click += тиражіToolStripMenuItem_Click;
            // 
            // складToolStripMenuItem
            //
            складToolStripMenuItem.Name = "складToolStripMenuItem";
            складToolStripMenuItem.Text = "Склад";
            складToolStripMenuItem.Click += складToolStripMenuItem_Click;
            //
            // замовленняToolStripMenuItem
            // 
            замовленняToolStripMenuItem.Name = "замовленняToolStripMenuItem";
            замовленняToolStripMenuItem.Size = new Size(87, 20);
            замовленняToolStripMenuItem.Text = "Замовлення";
            замовленняToolStripMenuItem.Click += замовленняToolStripMenuItem_Click;
            // 
            // звітиToolStripMenuItem
            // 
            звітиToolStripMenuItem.Name = "звітиToolStripMenuItem";
            звітиToolStripMenuItem.Size = new Size(47, 20);
            звітиToolStripMenuItem.Text = "Звіти";
            // 
            // системаToolStripMenuItem
            // 
            системаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { вхідToolStripMenuItem, проПрограмуToolStripMenuItem, вихідToolStripMenuItem });
            системаToolStripMenuItem.Name = "системаToolStripMenuItem";
            системаToolStripMenuItem.Size = new Size(66, 20);
            системаToolStripMenuItem.Text = "Система";
            // 
            // вхідToolStripMenuItem
            // 
            вхідToolStripMenuItem.Name = "вхідToolStripMenuItem";
            вхідToolStripMenuItem.Size = new Size(154, 22);
            вхідToolStripMenuItem.Text = "Вхід";
            // 
            // проПрограмуToolStripMenuItem
            // 
            проПрограмуToolStripMenuItem.Name = "проПрограмуToolStripMenuItem";
            проПрограмуToolStripMenuItem.Size = new Size(154, 22);
            проПрограмуToolStripMenuItem.Text = "Про програму";
            // 
            // вихідToolStripMenuItem
            // 
            вихідToolStripMenuItem.Name = "вихідToolStripMenuItem";
            вихідToolStripMenuItem.Size = new Size(154, 22);
            вихідToolStripMenuItem.Text = "Вихід";
            вихідToolStripMenuItem.Click += вихідToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "АІС Видавництво";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
        private ToolStripMenuItem системаToolStripMenuItem;
        private ToolStripMenuItem вхідToolStripMenuItem;
        private ToolStripMenuItem проПрограмуToolStripMenuItem;
        private ToolStripMenuItem вихідToolStripMenuItem;
    }
}
