using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class CaseTool : UserControl
{
    public CaseTool()
    {
        InitializeComponent();
    }

    private void ConvertButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text;
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter text to convert.";
                return;
            }

            var selectedCase = (CaseCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            OutputTextBox.Text = selectedCase switch
            {
                "UPPER CASE" => input.ToUpperInvariant(),
                "lower case" => input.ToLowerInvariant(),
                "Title Case" => ToTitleCase(input),
                "camelCase" => ToCamelCase(input),
                "PascalCase" => ToPascalCase(input),
                "snake_case" => ToSnakeCase(input),
                "KEBAB-CASE" => ToKebabCase(input),
                _ => input
            };
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private static string ToTitleCase(string input)
    {
        var words = input.Split(new[] { ' ', '_', '-', '.' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < words.Length; i++)
        {
            var word = words[i];
            if (word.Length > 0)
            {
                words[i] = char.ToUpperInvariant(word[0]) + word.Substring(1).ToLowerInvariant();
            }
        }
        return string.Join(" ", words);
    }

    private static string ToCamelCase(string input)
    {
        var pascal = ToPascalCase(input);
        if (pascal.Length > 0)
        {
            return char.ToLowerInvariant(pascal[0]) + pascal.Substring(1);
        }
        return pascal;
    }

    private static string ToPascalCase(string input)
    {
        var words = Regex.Split(input, @"[\s_\-\.]+")
            .Where(w => w.Length > 0)
            .Select(w => char.ToUpperInvariant(w[0]) + w.Substring(1).ToLowerInvariant());
        return string.Concat(words);
    }

    private static string ToSnakeCase(string input)
    {
        var spaced = Regex.Replace(input, @"(?<=[a-z])(?=[A-Z])", " ");
        var words = Regex.Split(spaced, @"[\s_\-\.]+")
            .Where(w => w.Length > 0)
            .Select(w => w.ToLowerInvariant());
        return string.Join("_", words);
    }

    private static string ToKebabCase(string input)
    {
        var spaced = Regex.Replace(input, @"(?<=[a-z])(?=[A-Z])", " ");
        var words = Regex.Split(spaced, @"[\s_\-\.]+")
            .Where(w => w.Length > 0)
            .Select(w => w.ToLowerInvariant());
        return string.Join("-", words);
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
    }
}
