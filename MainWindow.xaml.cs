using System.Windows;
using System.Windows.Controls;
using PNASystems_MutliTool.Services;
using PNASystems_MutliTool.Tools;

namespace PNASystems_MutliTool;

public partial class MainWindow : Window
{
    private readonly UpdateChecker _updateChecker = new();

    public MainWindow()
    {
        InitializeComponent();
        NavigateTo("Base64");
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string tag)
        {
            NavigateTo(tag);
        }
    }

    private void NavigateTo(string toolTag)
    {
        try
        {
            UserControl? control = toolTag switch
            {
                "Base64" => new Base64Tool(),
                "Hash" => new HashTool(),
                "Guid" => new GuidTool(),
                "Password" => new PasswordTool(),
                "NumberBase" => new NumberBaseTool(),
                "Url" => new UrlTool(),
                "Html" => new HtmlTool(),
                "Json" => new JsonTool(),
                "Jwt" => new JwtTool(),
                "Regex" => new RegexTool(),
                "TextDiff" => new TextDiffTool(),
                "CaseConverter" => new CaseTool(),
                "StringReverse" => new StringReverseTool(),
                "LoremIpsum" => new LoremIpsumTool(),
                "UnixTimestamp" => new UnixTimestampTool(),
                "ColorConverter" => new ColorConverterTool(),
                "FileChecksum" => new FileChecksumTool(),
                "AdvancedEncoding" => new AdvancedEncodingTool(),
                "AesEncryption" => new AesEncryptionTool(),
                "Fernet" => new FernetTool(),
                "FileEncryption" => new FileEncryptionTool(),
                "SciNotation" => new SciNotationTool(),
                "DataSize" => new DataSizeTool(),
                "MediaPlayer" => new MediaPlayerTool(),
                _ => null
            };

            if (control != null)
            {
                MainContent.Content = control;
                if (ContentScrollViewer != null)
                {
                    ContentScrollViewer.ScrollToTop();
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Tool error: {ex.Message}\n\n{ex.GetType().Name}\n\n{ex.InnerException?.Message}", "Error");
        }
    }

    private async void CheckUpdateButton_Click(object sender, RoutedEventArgs e)
    {
        CheckUpdateButton.IsEnabled = false;
        UpdateStatusText.Text = "Checking for updates...";

        await _updateChecker.CheckForUpdatesAsync();

        if (_updateChecker.IsUpdateAvailable)
        {
            var result = MessageBox.Show(
                $"A newer version ({_updateChecker.LatestVersion}) is available!\n\nWould you like to open the release page?",
                "Update Available",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (result == MessageBoxResult.Yes && _updateChecker.ReleaseUrl != null)
            {
                try
                {
                    var psi = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = _updateChecker.ReleaseUrl,
                        UseShellExecute = true
                    };
                    System.Diagnostics.Process.Start(psi);
                }
                catch
                {
                    UpdateStatusText.Text = "Could not open browser. Visit: " + _updateChecker.ReleaseUrl;
                }
            }

            UpdateStatusText.Text = $"Update {_updateChecker.LatestVersion} available";
        }
        else if (_updateChecker.LatestVersion != null)
        {
            UpdateStatusText.Text = $"You are up to date (v{_updateChecker.LatestVersion})";
        }
        else
        {
            UpdateStatusText.Text = "Could not check for updates. Check your connection.";
        }

        CheckUpdateButton.IsEnabled = true;
    }
}
