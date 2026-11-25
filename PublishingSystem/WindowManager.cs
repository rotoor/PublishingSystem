namespace PublishingSystem;

// Звичайні (немодальні) вікна. Повторний виклик меню активує вже відкрите вікно.
internal static class WindowManager
{
    private static readonly Dictionary<string, Form> OpenWindows = new(StringComparer.Ordinal);

    public static void CloseAll()
    {
        foreach (Form form in OpenWindows.Values.ToArray())
            if (!form.IsDisposed) form.Close();
        OpenWindows.Clear();
    }

    public static T Open<T>(string key, Func<T> factory) where T : Form
    {
        if (OpenWindows.TryGetValue(key, out Form? current) && !current.IsDisposed)
        {
            if (current.WindowState == FormWindowState.Minimized)
                current.WindowState = FormWindowState.Normal;
            current.BringToFront();
            current.Activate();
            return (T)current;
        }

        T form = factory();
        UiTheme.DecorateForm(form, key);
        if (!Database.CanWrite) UiTheme.ApplyReadOnly(form);
        OpenWindows[key] = form;
        form.FormClosed += (_, _) =>
        {
            if (OpenWindows.TryGetValue(key, out Form? tracked) && ReferenceEquals(tracked, form))
                OpenWindows.Remove(key);
        };
        // Головне вікно розгорнуте на весь екран. Без Owner воно може
        // перекривати інші немодальні форми під час перемикання.
        // Show(owner) НЕ є модальним: усі дочірні форми можна відкривати
        // та використовувати одночасно, і вони залишаються над головною.
        Form1? mainForm = Application.OpenForms.OfType<Form1>().FirstOrDefault();
        if (mainForm is not null)
            form.Show(mainForm);
        else
            form.Show();

        return form;
    }
}
