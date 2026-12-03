namespace RailwayErp.MvvmDemo.Views;

public partial class LogsPage : ContentPage
{
    private List<string> _allLines = new();

    public LogsPage()
    {
        InitializeComponent();
        LevelPicker.SelectedIndex = 0;
        LoadLogs();
    }

    private void LoadLogs()
    {
        string logsDir = Path.Combine(FileSystem.AppDataDirectory, "logs");
        if (!Directory.Exists(logsDir))
        {
            FilePathLabel.Text = "Папка логів ще не створена";
            return;
        }

        var latestFile = Directory.GetFiles(logsDir, "app-*.log")
                                  .OrderByDescending(f => f)
                                  .FirstOrDefault();
        if (latestFile == null)
        {
            FilePathLabel.Text = "Лог-файли відсутні";
            return;
        }

        FilePathLabel.Text = $"Файл: {latestFile}";
        using var fs = new FileStream(latestFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var sr = new StreamReader(fs);
        _allLines = sr.ReadToEnd()
                      .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                      .Reverse()
                      .Take(100)
                      .ToList();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string selected = LevelPicker.SelectedItem?.ToString() ?? "ALL";
        LogsCollection.ItemsSource = selected == "ALL"
            ? _allLines
            : _allLines.Where(l => l.Contains($"[{selected}]")).ToList();
    }

    private void OnFilterChanged(object sender, EventArgs e) => ApplyFilter();
    private void OnRefreshClicked(object sender, EventArgs e) => LoadLogs();
}
