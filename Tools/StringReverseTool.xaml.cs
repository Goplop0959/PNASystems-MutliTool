using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class StringReverseTool : UserControl
{
    public StringReverseTool()
    {
        InitializeComponent();
    }

    private void ReverseButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text;
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter text to reverse.";
                return;
            }

            var chars = input.ToCharArray();
            Array.Reverse(chars);
            OutputTextBox.Text = new string(chars);
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private void ReverseWordsButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text;
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter text to reverse words.";
                return;
            }

            var words = input.Split(' ');
            Array.Reverse(words);
            OutputTextBox.Text = string.Join(" ", words);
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
