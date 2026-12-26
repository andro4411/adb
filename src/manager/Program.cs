using System.Diagnostics;
using System.Drawing;
using System.Text.Json;

namespace AdbBrowser.Manager;

internal sealed class Profile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "New profile";
    public string ProxyServer { get; set; } = "";
}

internal sealed class Preferences
{
    public string ChromiumPath { get; set; } = "";
    public bool Russian { get; set; }
    public bool Dark { get; set; } = true;
}

internal sealed class MainForm : Form
{
    private readonly string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ADB Browser");
    private string ProfilesDir => Path.Combine(root, "profiles");
    private string MetadataFile => Path.Combine(root, "profiles.json");
    private string SettingsFile => Path.Combine(root, "manager-settings.json");
    private readonly ListBox list = new() { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Segoe UI", 10) };
    private readonly Label tagline = new() { AutoSize = true };
    private readonly Label footer = new() { Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button open = new() { AutoSize = true }, create = new() { AutoSize = true }, rename = new() { AutoSize = true }, delete = new() { AutoSize = true }, proxy = new() { AutoSize = true }, locate = new() { AutoSize = true }, language = new() { AutoSize = true }, appearance = new() { AutoSize = true };
    private List<Profile> profiles = new();
    private Preferences preferences = new();
    private Color surface, card, textColor;
    private readonly Color blue = Color.FromArgb(45, 139, 255);

    public MainForm()
    {
        Directory.CreateDirectory(ProfilesDir);
        LoadPreferences();
        Text = "ADB Browser";
        MinimumSize = new Size(720, 470);
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BuildLayout();
        LoadProfiles();
        ApplyTheme();
        ApplyLanguage();
    }

    private void BuildLayout()
    {
        var rootGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(22) };
        rootGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        rootGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rootGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        Controls.Add(rootGrid);

        var header = new Panel { Dock = DockStyle.Fill };
        header.Controls.Add(new Label { Text = "ADB", Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = Color.FromArgb(54, 190, 255), AutoSize = true, Location = new Point(0, 0) });
        header.Controls.Add(new Label { Text = "ADB Browser", Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = true, Location = new Point(96, 3) });
        tagline.Location = new Point(98, 42);
        header.Controls.Add(tagline);
        rootGrid.Controls.Add(header, 0, 0);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        body.Controls.Add(list, 0, 0);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(16, 0, 0, 0) };
        foreach (var button in new[] { open, create, rename, delete, proxy, locate, language, appearance })
        {
            button.Width = 190;
            button.Height = 40;
            button.Margin = new Padding(0, 0, 0, 9);
            actions.Controls.Add(button);
        }
        body.Controls.Add(actions, 1, 0);
        rootGrid.Controls.Add(body, 0, 1);
        rootGrid.Controls.Add(footer, 0, 2);

        open.Click += (_, _) => LaunchProfile();
        create.Click += (_, _) => CreateProfile();
        rename.Click += (_, _) => RenameProfile();
        delete.Click += (_, _) => DeleteProfile();
        proxy.Click += (_, _) => ConfigureProxy();
        locate.Click += (_, _) => SelectChromium();
        language.Click += (_, _) => { preferences.Russian = !preferences.Russian; SavePreferences(); ApplyLanguage(); };
        appearance.Click += (_, _) => { preferences.Dark = !preferences.Dark; SavePreferences(); ApplyTheme(); ApplyLanguage(); };
        list.SelectedIndexChanged += (_, _) => UpdateButtons();
        list.DoubleClick += (_, _) => LaunchProfile();
    }

    private void LoadPreferences()
    {
        try
        {
            if (File.Exists(SettingsFile))
                preferences = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(SettingsFile)) ?? new Preferences();
        }
        catch { preferences = new Preferences(); }
    }

    private void SavePreferences()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(SettingsFile, JsonSerializer.Serialize(preferences, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void LoadProfiles()
    {
        try
        {
            if (File.Exists(MetadataFile))
                profiles = JsonSerializer.Deserialize<List<Profile>>(File.ReadAllText(MetadataFile)) ?? new();
        }
        catch { profiles = new(); }
        profiles = profiles.Where(p => !string.IsNullOrWhiteSpace(p.Id) && p.Id.All(Uri.IsHexDigit)).ToList();
        SaveProfiles();
        RefreshProfiles();
    }

    private void SaveProfiles()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(MetadataFile, JsonSerializer.Serialize(profiles, new JsonSerializerOptions { WriteIndented = true }));
    }

    private Profile? Selected => list.SelectedItem as Profile;

    private void RefreshProfiles()
    {
        int selected = list.SelectedIndex;
        list.BeginUpdate();
        list.Items.Clear();
        foreach (var profile in profiles.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase))
            list.Items.Add(profile);
        list.DisplayMember = nameof(Profile.Name);
        list.EndUpdate();
        if (list.Items.Count > 0) list.SelectedIndex = Math.Clamp(selected, 0, list.Items.Count - 1);
        UpdateButtons();
    }

    private void CreateProfile()
    {
        string? name = AskText(T("Profile name", "Название профиля"), "");
        if (string.IsNullOrWhiteSpace(name)) return;
        var profile = new Profile { Name = name.Trim() };
        Directory.CreateDirectory(Path.Combine(ProfilesDir, profile.Id));
        profiles.Add(profile);
        SaveProfiles();
        RefreshProfiles();
        list.SelectedItem = profile;
    }

    private void RenameProfile()
    {
        var profile = Selected;
        if (profile == null) return;
        string? name = AskText(T("New profile name", "Новое название профиля"), profile.Name);
        if (string.IsNullOrWhiteSpace(name)) return;
        profile.Name = name.Trim();
        SaveProfiles();
        RefreshProfiles();
    }

    private void DeleteProfile()
    {
        var profile = Selected;
        if (profile == null) return;
        string folder = Path.Combine(ProfilesDir, profile.Id);
        string[] locks = { "SingletonLock", "SingletonCookie", "SingletonSocket" };
        if (Directory.Exists(folder) && locks.Any(x => File.Exists(Path.Combine(folder, x)) || Directory.Exists(Path.Combine(folder, x))))
        {
            MessageBox.Show(T("Close this profile in Chromium before deleting it.", "Перед удалением закройте этот профиль в Chromium."), "ADB Browser", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string question = T("Delete this profile and all its local browsing data?", "Удалить профиль и все его локальные данные?");
        if (MessageBox.Show(question, "ADB Browser", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        profiles.Remove(profile);
        SaveProfiles();
        RefreshProfiles();
    }

    private void ConfigureProxy()
    {
        var profile = Selected;
        if (profile == null) return;
        string? value = AskText(T("Profile proxy", "Прокси профиля"), profile.ProxyServer);
        if (value == null) return;
        value = value.Trim();
        if (value.Length > 0 && !IsValidProxy(value))
        {
            MessageBox.Show(T("Enter a proxy as host:port or scheme://host:port (http, https, or socks5).", "Укажите прокси в формате host:port или scheme://host:port (http, https или socks5)."), "ADB Browser", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        profile.ProxyServer = value;
        SaveProfiles();
        ApplyLanguage();
    }

    private static bool IsValidProxy(string value)
    {
        string candidate = value.Contains("://", StringComparison.Ordinal) ? value : "http://" + value;
        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri)) return false;
        return (uri.Scheme == "http" || uri.Scheme == "https" || uri.Scheme == "socks5") && !string.IsNullOrWhiteSpace(uri.Host) && uri.Port > 0;
    }

    private void LaunchProfile()
    {
        var profile = Selected;
        if (profile == null) return;
        if (!File.Exists(preferences.ChromiumPath))
        {
            string bundledChromium = Path.Combine(AppContext.BaseDirectory, "Browser", "chrome.exe");
            if (File.Exists(bundledChromium))
            {
                preferences.ChromiumPath = bundledChromium;
                SavePreferences();
            }
            else
            {
                SelectChromium();
                if (!File.Exists(preferences.ChromiumPath)) return;
            }
        }
        string folder = Path.Combine(ProfilesDir, profile.Id);
        Directory.CreateDirectory(folder);
        var start = new ProcessStartInfo(preferences.ChromiumPath)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(preferences.ChromiumPath)!
        };
        start.ArgumentList.Add("--user-data-dir=" + folder);
        if (!string.IsNullOrWhiteSpace(profile.ProxyServer))
        {
            string proxyValue = profile.ProxyServer.Contains("://", StringComparison.Ordinal) ? profile.ProxyServer : "http://" + profile.ProxyServer;
            start.ArgumentList.Add("--proxy-server=" + proxyValue);
        }
        start.ArgumentList.Add("--no-first-run");
        start.ArgumentList.Add("--no-default-browser-check");
        try { Process.Start(start); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "ADB Browser", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void SelectChromium()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Chromium executable (chrome.exe)|chrome.exe",
            Title = T("Select the built Chromium executable", "Выберите собранный Chromium")
        };
        if (File.Exists(preferences.ChromiumPath)) dialog.InitialDirectory = Path.GetDirectoryName(preferences.ChromiumPath);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            preferences.ChromiumPath = dialog.FileName;
            SavePreferences();
            ApplyLanguage();
        }
    }

    private void UpdateButtons()
    {
        bool hasSelection = Selected != null;
        open.Enabled = rename.Enabled = delete.Enabled = proxy.Enabled = hasSelection;
    }

    private string T(string english, string russian) => preferences.Russian ? russian : english;

    private void ApplyLanguage()
    {
        open.Text = T("Open profile", "Открыть профиль");
        create.Text = T("Create profile", "Создать профиль");
        rename.Text = T("Rename", "Переименовать");
        delete.Text = T("Delete", "Удалить");
        proxy.Text = T("Set proxy…", "Настроить прокси…");
        locate.Text = T("Locate Chromium…", "Найти Chromium…");
        language.Text = preferences.Russian ? "English" : "Русский";
        appearance.Text = preferences.Dark ? T("Light theme", "Светлая тема") : T("Dark theme", "Тёмная тема");
        tagline.Text = T("Local profiles · Your data stays on this PC", "Локальные профили · Данные остаются на компьютере");
        footer.Text = Selected == null
            ? T("Chromium engine · Profile data stored locally", "Движок Chromium · Данные профилей хранятся локально")
            : string.IsNullOrWhiteSpace(Selected.ProxyServer)
                ? T("Proxy: direct connection", "Прокси: прямое подключение")
                : T("Proxy: ", "Прокси: ") + Selected.ProxyServer;
    }

    private void ApplyTheme()
    {
        surface = preferences.Dark ? Color.FromArgb(17, 21, 34) : Color.FromArgb(245, 247, 251);
        card = preferences.Dark ? Color.FromArgb(27, 33, 50) : Color.White;
        textColor = preferences.Dark ? Color.FromArgb(235, 241, 255) : Color.FromArgb(31, 43, 65);
        BackColor = surface;
        ForeColor = textColor;
        ApplyThemeTo(this);
        list.BackColor = card;
        list.ForeColor = textColor;
        foreach (var button in new[] { open, create, rename, delete, proxy, locate, language, appearance })
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = preferences.Dark ? Color.FromArgb(54, 67, 94) : Color.FromArgb(218, 225, 237);
            button.BackColor = button == open || button == create ? blue : card;
            button.ForeColor = button == open || button == create ? Color.White : textColor;
        }
    }

    private void ApplyThemeTo(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            if (child is ListBox) continue;
            child.BackColor = child is Button ? card : surface;
            child.ForeColor = textColor;
            if (child.HasChildren) ApplyThemeTo(child);
        }
    }

    private static string? AskText(string title, string initial)
    {
        using var dialog = new Form { Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false, ClientSize = new Size(390, 130) };
        var input = new TextBox { Text = initial, Location = new Point(14, 22), Width = 360 };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(214, 78), Width = 75 };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(299, 78), Width = 75 };
        dialog.Controls.AddRange(new Control[] { input, ok, cancel });
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;
        return dialog.ShowDialog() == DialogResult.OK ? input.Text : null;
    }
}

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
