namespace PublishingSystem
{
    partial class GenresForm
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.DataGridView dataGridView1 = null!;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1 = null!;
        private System.Windows.Forms.ToolStripMenuItem редагуватиToolStripMenuItem = null!;
        private System.Windows.Forms.ToolStripMenuItem видалитиToolStripMenuItem = null!;
        private System.Windows.Forms.Label label1 = null!;
        private System.Windows.Forms.Label label2 = null!;
        private System.Windows.Forms.Label label3 = null!;
        private System.Windows.Forms.Label label4 = null!;
        private System.Windows.Forms.TextBox textBox1 = null!;
        private System.Windows.Forms.TextBox textBox2 = null!;
        private System.Windows.Forms.TextBox textBox3 = null!;
        private System.Windows.Forms.TextBox textBox4 = null!;
        private System.Windows.Forms.Button button1 = null!;
        private System.Windows.Forms.Button button2 = null!;

        private TextBox searchBox = null!;
        private Label searchLabel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            редагуватиToolStripMenuItem = new ToolStripMenuItem();
            видалитиToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            searchBox = new TextBox();
            searchLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            //
            // searchBox
            //
            searchBox.Name = "searchBox";
            searchBox.Location = new Point(140, 24);
            searchBox.Size = new Size(490, 23);
            searchLabel.Name = "searchLabel";
            searchLabel.Text = "Пошук:";
            searchLabel.Location = new Point(30, 27);
            searchLabel.Size = new Size(100, 21);
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(30, 60);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(600, 300);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellMouseDown += dataGridView1_CellMouseDown;
            dataGridView1.DoubleClick += dataGridView1_DoubleClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { редагуватиToolStripMenuItem, видалитиToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(135, 48);
            // 
            // редагуватиToolStripMenuItem
            // 
            редагуватиToolStripMenuItem.Name = "редагуватиToolStripMenuItem";
            редагуватиToolStripMenuItem.Size = new Size(134, 22);
            редагуватиToolStripMenuItem.Text = "Редагувати";
            редагуватиToolStripMenuItem.Click += редагуватиToolStripMenuItem_Click;
            // 
            // видалитиToolStripMenuItem
            // 
            видалитиToolStripMenuItem.Name = "видалитиToolStripMenuItem";
            видалитиToolStripMenuItem.Size = new Size(134, 22);
            видалитиToolStripMenuItem.Text = "Видалити";
            видалитиToolStripMenuItem.Click += видалитиToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label1.Location = new Point(70, 384);
            label1.Name = "label1";
            label1.Size = new Size(105, 21);
            label1.TabIndex = 1;
            label1.Text = "Код жанру:";
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label2.Location = new Point(70, 416);
            label2.Name = "label2";
            label2.Size = new Size(105, 21);
            label2.TabIndex = 2;
            label2.Text = "Назва жанру:";
            // 
            // label3
            // 
            label3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label3.Location = new Point(35, 448);
            label3.Name = "label3";
            label3.Size = new Size(145, 21);
            label3.TabIndex = 3;
            label3.Text = "Вікове обмеження:";
            // 
            // label4
            // 
            label4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            label4.Location = new Point(70, 480);
            label4.Name = "label4";
            label4.Size = new Size(105, 21);
            label4.TabIndex = 4;
            label4.Text = "Опис:";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ActiveCaption;
            textBox1.Font = new Font("Microsoft Sans Serif", 8.25F);
            textBox1.Location = new Point(180, 380);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(81, 20);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Microsoft Sans Serif", 8.25F);
            textBox2.Location = new Point(180, 412);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(450, 20);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Microsoft Sans Serif", 8.25F);
            textBox3.Location = new Point(180, 444);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(81, 20);
            textBox3.TabIndex = 3;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Microsoft Sans Serif", 8.25F);
            textBox4.Location = new Point(180, 476);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(450, 20);
            textBox4.TabIndex = 4;
            // 
            // button1
            // 
            button1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            button1.Location = new Point(200, 510);
            button1.Name = "button1";
            button1.Size = new Size(150, 30);
            button1.TabIndex = 5;
            button1.Text = "Зберегти";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            button2.Location = new Point(365, 510);
            button2.Name = "button2";
            button2.Size = new Size(150, 30);
            button2.TabIndex = 6;
            button2.Text = "Відміна";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // GenresForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(684, 561);
            Controls.Add(dataGridView1);
            Controls.Add(searchLabel);
            Controls.Add(searchBox);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(button1);
            Controls.Add(button2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GenresForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Жанри";
            Shown += GenresForm_Shown;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
