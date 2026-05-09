using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class Base64Tool : UserControl
{
    public Base64Tool()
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
                OutputTextBox.Text = "Please enter text to encode.";
                return;
            }
            var bytes = Encoding.UTF8.GetBytes(input);
            OutputTextBox.Text = Convert.ToBase64String(bytes);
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
                OutputTextBox.Text = "Please enter Base64 text to decode.";
                return;
            }
            var bytes = Convert.FromBase64String(input);
            OutputTextBox.Text = Encoding.UTF8.GetString(bytes);
        }
        catch (FormatException)
        {
            OutputTextBox.Text = "Error: Invalid Base64 input.";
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
