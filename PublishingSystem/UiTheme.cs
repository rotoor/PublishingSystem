using System.Drawing.Drawing2D;

namespace PublishingSystem;

// Єдина візуальна тема. Логіку існуючих форм не змінює.
internal static class UiTheme
{
    private static readonly Color Background = Color.FromArgb(234, 244, 252);
    private static readonly Color Header = Color.FromArgb(213, 232, 247);
    private static readonly Color Ink = Color.FromArgb(34, 67, 104);
    private static readonly Color Accent = Color.FromArgb(45, 111, 167);
    private static readonly Dictionary<string, string> Titles = new()
    {
        ["books"] = "Книги видавництва", ["authors"] = "Автори",
        ["customers"] = "Покупці", ["orders"] = "Замовлення",
        ["printruns"] = "Тиражі", ["stock"] = "Складський облік",
        ["genres"] = "Жанри", ["printers"] = "Друкарні",
        ["report:chooseorder"] = "Специфікація замовлення"
    };
    private static readonly Dictionary<string, string> Icons = new()
    {
        ["printruns"] = "runs", ["stock"] = "warehouse",
        ["report:chooseorder"] = "reports"
    };
    private static string Assets => Path.Combine(AppContext.BaseDirectory, "Resources");
    public static Icon WindowIcon()
    {
        string path = Path.Combine(Assets, "publisher.ico");
        return File.Exists(path) ? new Icon(path) : SystemIcons.Application;
    }
    public static Image Image(string key, int size = 28)
    {
        string path = Path.Combine(Assets, "icons", key + ".png");
        if (!File.Exists(path)) return new Bitmap(size, size);
        using var original = System.Drawing.Image.FromFile(path);
        return new Bitmap(original, new Size(size, size));
    }
    public static void ApplyMain(Form form, MenuStrip menu)
    {
        form.Icon = WindowIcon();
        form.BackColor = Background;
        // У конструкторі головної форми фон і заголовки задані статично.
        // Повторно їх не додаємо при запуску.
        if (form.BackgroundImage is null)
        {
            string path = Path.Combine(Assets, "background.jpg");
            if (File.Exists(path))
            {
                form.BackgroundImage = System.Drawing.Image.FromFile(path);
                form.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }
        menu.BackColor = Header;
        menu.ForeColor = Ink;
        menu.RenderMode = ToolStripRenderMode.System;
        menu.Font = new Font("Segoe UI", 10F);
    }
    public static void DecorateForm(Form form, string key)
    {
        if (form.Tag as string == "theme") return;
        form.Tag = "theme";
        form.SuspendLayout();
        form.Icon = WindowIcon();
        form.BackColor = Background;
        // Заголовки основних форм уже знаходяться в *.Designer.cs, тому
        // НЕ пересуваємо елементи повторно. Для динамічних форм звітів залишили
        // резервний шлях створення заголовка під час запуску.
        if (form.Controls.Find("designerBanner", false).Length == 0)
        {
            const int bannerHeight = 55;
            foreach (Control control in form.Controls.Cast<Control>().ToArray())
                if (control.Dock == DockStyle.None) control.Top += bannerHeight;
            form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + bannerHeight);
            var banner = new Panel { Dock = DockStyle.Top, Height = bannerHeight, BackColor = Header };
            var imageKey = Icons.TryGetValue(key, out var v) ? v : key;
            var picture = new PictureBox
            {
                Image = Image(imageKey, 40), Location = new Point(25, 7),
                Size = new Size(40, 40), SizeMode = PictureBoxSizeMode.Zoom
            };
            var label = new Label
            {
                Text = Titles.TryGetValue(key, out var t) ? t : form.Text,
                Location = new Point(80, 9),
                Size = new Size(Math.Max(300, form.ClientSize.Width - 110), 39),
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Ink, BackColor = Color.Transparent
            };
            banner.Controls.Add(picture);
            banner.Controls.Add(label);
            form.Controls.Add(banner);
            banner.BringToFront();
        }
        foreach (var grid in Controls(form).OfType<DataGridView>())
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(187, 216, 239);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(68, 135, 190);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.GridColor = Color.FromArgb(204, 220, 235);
            grid.BorderStyle = BorderStyle.FixedSingle;
        }
        foreach (var labelItem in Controls(form).OfType<Label>())
            if (labelItem.Parent?.Name != "designerBanner") labelItem.ForeColor = Ink;
        form.ResumeLayout(true);
    }
    private static IEnumerable<Control> Controls(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            yield return control;
            foreach (Control child in Controls(control)) yield return child;
        }
    }
    public static void ApplyReadOnly(Form form)
    {
        foreach (var control in Controls(form))
        {
            if (control is Button button &&
                (button.Name.StartsWith("save", StringComparison.OrdinalIgnoreCase) ||
                 button.Name == "button1"))
                button.Enabled = false;
            if (control is DataGridView grid && grid.ContextMenuStrip is ContextMenuStrip menu)
                foreach (ToolStripItem item in menu.Items)
                    if (item is ToolStripMenuItem edit &&
                        (edit.Text.Contains("Редагува", StringComparison.OrdinalIgnoreCase) ||
                         edit.Text.Contains("Видал", StringComparison.OrdinalIgnoreCase)))
                        edit.Enabled = false;
        }
    }
}
