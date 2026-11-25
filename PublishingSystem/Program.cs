namespace PublishingSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var login = new LoginForm();
        if (login.ShowDialog() != DialogResult.OK || login.Session is null) return;
        Database.Activate(login.Session);
        Application.Run(new Form1());
    }
}
