namespace PublishingSystem;

// Окрема форма авторизації, налаштована у LoginForm.Designer.cs.
internal partial class LoginForm : Form
{
    public DatabaseSession? Session { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
        Shown += (_, _) =>
        {
            Activate();
            username.Focus();
        };
    }

    private void TryLogin(object? sender, EventArgs e)
    {
        login.Enabled = false;
        try
        {
            Session = Database.Authenticate(username.Text, password.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося увійти в MySQL. Перевірте ім'я, пароль та роботу сервера.\n" + ex.Message,
                "Помилка входу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            password.SelectAll();
            password.Focus();
        }
        finally { login.Enabled = true; }
    }
}
