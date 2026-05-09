using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class GuidTool : UserControl
{
    public GuidTool()
    {
        InitializeComponent();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(CountTextBox.Text, out var count) || count < 1 || count > 1000)
            {
                OutputTextBox.Text = "Please enter a count between 1 and 1000.";
                return;
            }

            var format = (FormatCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            var sb = new StringBuilder();

            for (int i = 0; i < count; i++)
            {
                var guid = Guid.NewGuid();
                var formatted = format switch
                {
                    string s when s.StartsWith("N") => guid.ToString("N"),
                    string s when s.StartsWith("B") => guid.ToString("B"),
                    string s when s.StartsWith("P") => guid.ToString("P"),
                    string s when s.Contains("Upper") => guid.ToString("D").ToUpperInvariant(),
                    _ => guid.ToString("D")
                };
                sb.AppendLine(formatted);
            }

            OutputTextBox.Text = sb.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private async void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(OutputTextBox.Text))
        {
            try
            {
                Clipboard.SetText(OutputTextBox.Text);
            }
            catch
            {
                await Task.Delay(100);
                try { Clipboard.SetText(OutputTextBox.Text); } catch { }
            }
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Clear();
    }
}
