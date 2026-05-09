using System.Net;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class HtmlTool : UserControl
{
    public HtmlTool()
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
                OutputTextBox.Text = "Please enter text to HTML-encode.";
                return;
            }
            OutputTextBox.Text = WebUtility.HtmlEncode(input);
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
                OutputTextBox.Text = "Please enter HTML-encoded text to decode.";
                return;
            }
            OutputTextBox.Text = WebUtility.HtmlDecode(input);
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
