namespace PublishingSystem;

internal partial class AboutForm
{
    private System.ComponentModel.IContainer? components = null;
    private PictureBox logo = null!;
    private Label title = null!;
    private Panel line = null!;
    private Label details = null!;
    private Button close = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
        logo = new PictureBox();
        title = new Label();
        line = new Panel();
        details = new Label();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
        SuspendLayout();
        logo.Name = "logo";
        logo.Image = (Image?)resources.GetObject("logo.Image");
        logo.Location = new Point(29, 22);
        logo.Size = new Size(65, 65);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        title.Name = "title";
        title.Text = "ІНФОРМАЦІЙНА СИСТЕМА\nВИДАВНИЦТВА";
        title.Location = new Point(111, 24);
        title.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(35, 74, 116);
        title.AutoSize = true;
        line.Name = "line";
        line.Location = new Point(28, 99);
        line.Size = new Size(532, 2);
        line.BackColor = Color.FromArgb(181, 211, 235);
        details.Name = "details";
        details.Text = "Назва проєкту: «Видавництво»\nРозробник: Радчук Гліб\nНавчальна група: ІСТ-41\nЗаклад освіти: НУВГП\nДисципліна: Проєктування та розробка інформаційних систем\n\nПризначення: облік книг, авторів, покупців, замовлень,\nтиражів, складських операцій та формування звітів.\nТехнології: C#, Windows Forms, .NET 8, MySQL 8.";
        details.Location = new Point(30, 118);
        details.Size = new Size(535, 243);
        details.Font = new Font("Segoe UI", 10F);
        details.ForeColor = Color.FromArgb(36, 61, 85);
        close.Name = "close";
        close.Text = "Закрити";
        close.Location = new Point(437, 363);
        close.Size = new Size(120, 31);
        close.Click += close_Click;
        AcceptButton = close;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Text = "Про програму — Видавництво";
        Name = "AboutForm";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(590, 405);
        BackColor = Color.FromArgb(234, 244, 252);
        Font = new Font("Segoe UI", 10F);
        Icon = (Icon?)resources.GetObject("$this.Icon");
        Controls.Add(logo);
        Controls.Add(title);
        Controls.Add(line);
        Controls.Add(details);
        Controls.Add(close);
        ((System.ComponentModel.ISupportInitialize)logo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
