using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class UrlTool : UserControl
{
    public UrlTool()
    {
        InitializeComponent();
    }

    private void EncodeButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text;
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter text to URL-encode.";
                return;
            }
            OutputTextBox.Text = Uri.EscapeDataString(input);
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private void DecodeButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter URL-encoded text to decode.";
                return;
            }
            OutputTextBox.Text = Uri.UnescapeDataString(input);
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
    }
}
