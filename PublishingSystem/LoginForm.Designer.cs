namespace PublishingSystem;

internal partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private TextBox username = null!;
    private TextBox password = null!;
    private Button login = null!;
    private Button cancel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Label usernameLabel = null!;
    private Label passwordLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        username = new TextBox();
        password = new TextBox();
        login = new Button();
        cancel = new Button();
        titleLabel = new Label();
        subtitleLabel = new Label();
        usernameLabel = new Label();
        passwordLabel = new Label();
        SuspendLayout();
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "АВТОРИЗАЦІЯ";
        titleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(34, 67, 105);
        titleLabel.Location = new Point(24, 17);
        titleLabel.AutoSize = true;
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Text = "Введіть дані облікового запису MySQL";
        subtitleLabel.ForeColor = Color.FromArgb(78, 107, 137);
        subtitleLabel.Location = new Point(26, 52);
        subtitleLabel.AutoSize = true;
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Text = "Логін:";
        usernameLabel.Location = new Point(26, 97);
        usernameLabel.AutoSize = true;
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Text = "Пароль:";
        passwordLabel.Location = new Point(26, 139);
        passwordLabel.AutoSize = true;
        username.Name = "username";
        username.Width = 285;
        username.Location = new Point(112, 93);
        username.PlaceholderText = "Наприклад, publisher_admin";
        password.Name = "password";
        password.Width = 285;
        password.Location = new Point(112, 135);
        password.PasswordChar = '*';
        login.Name = "login";
        login.Text = "Увійти";
        login.Size = new Size(138, 34);
        login.Location = new Point(112, 190);
        login.Click += TryLogin;
        cancel.Name = "cancel";
        cancel.Text = "Скасувати";
        cancel.Size = new Size(128, 34);
        cancel.Location = new Point(269, 190);
        cancel.DialogResult = DialogResult.Cancel;
        AcceptButton = login;
        CancelButton = cancel;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Text = "Вхід у систему видавництва";
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        // На старті немає головної форми-власника: окрему кнопку на панелі задач залишаємо.
        ShowInTaskbar = true;
        ClientSize = new Size(420, 276);
        BackColor = Color.FromArgb(234, 244, 252);
        Font = new Font("Segoe UI", 10F);
        Icon = (Icon?)resources.GetObject("$this.Icon");
        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(usernameLabel);
        Controls.Add(username);
        Controls.Add(passwordLabel);
        Controls.Add(password);
        Controls.Add(login);
        Controls.Add(cancel);
        ResumeLayout(false);
        PerformLayout();
    }
}
