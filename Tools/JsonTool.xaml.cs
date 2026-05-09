using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class JsonTool : UserControl
{
    public JsonTool()
    {
        InitializeComponent();
    }

    private void FormatButton_Click(object sender, RoutedEventArgs e)
    {
        ProcessJson(true);
    }

    private void ValidateButton_Click(object sender, RoutedEventArgs e)
    {
        var input = InputTextBox.Text?.Trim();
        if (string.IsNullOrEmpty(input))
        {
            StatusText.Text = "Please enter JSON to validate.";
            StatusText.Foreground = (System.Windows.Media.Brush)FindResource("WarningBrush");
            return;
        }

        try
        {
            JsonDocument.Parse(input);
            StatusText.Text = "Valid JSON!";
            StatusText.Foreground = (System.Windows.Media.Brush)FindResource("SuccessBrush");
        }
        catch (JsonException ex)
        {
            StatusText.Text = $"Invalid JSON: {ex.Message}";
            StatusText.Foreground = (System.Windows.Media.Brush)FindResource("ErrorBrush");
        }
    }

    private void MinifyButton_Click(object sender, RoutedEventArgs e)
    {
        ProcessJson(false);
    }

    private void ProcessJson(bool format)
    {
        var input = InputTextBox.Text?.Trim();
        if (string.IsNullOrEmpty(input))
        {
            OutputTextBox.Text = "Please enter JSON.";
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(input);
            using var stream = new MemoryStream();
            var options = new JsonWriterOptions
            {
                Indented = format,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            using (var writer = new Utf8JsonWriter(stream, options))
            {
                doc.WriteTo(writer);
            }

            OutputTextBox.Text = Encoding.UTF8.GetString(stream.ToArray());
            StatusText.Text = format ? "Formatted successfully" : "Minified successfully";
            StatusText.Foreground = (System.Windows.Media.Brush)FindResource("SuccessBrush");
        }
        catch (JsonException ex)
        {
            OutputTextBox.Text = $"Invalid JSON: {ex.Message}";
            StatusText.Text = "Error";
            StatusText.Foreground = (System.Windows.Media.Brush)FindResource("ErrorBrush");
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
        StatusText.Text = "";
    }
}
