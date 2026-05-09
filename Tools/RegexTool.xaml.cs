using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class RegexTool : UserControl
{
    public RegexTool()
    {
        InitializeComponent();
    }

    private void TestButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var pattern = PatternTextBox.Text;
            var input = InputTextBox.Text;

            if (string.IsNullOrEmpty(pattern))
            {
                MatchCountText.Text = "Please enter a regex pattern.";
                return;
            }

            var options = RegexOptions.None;
            if (IgnoreCaseCheck.IsChecked == true) options |= RegexOptions.IgnoreCase;
            if (MultilineCheck.IsChecked == true) options |= RegexOptions.Multiline;
            if (SinglelineCheck.IsChecked == true) options |= RegexOptions.Singleline;

            var regex = new Regex(pattern, options);
            var matches = regex.Matches(input ?? "");

            MatchCountText.Text = $"{matches.Count} match(es) found";

            var items = new List<string>();
            foreach (Match match in matches)
            {
                items.Add($"Index {match.Index}: \"{match.Value}\"");
            }

            MatchesListBox.ItemsSource = items;
        }
        catch (RegexParseException ex)
        {
            MatchCountText.Text = $"Invalid regex: {ex.Message}";
            MatchesListBox.ItemsSource = null;
        }
        catch (Exception ex)
        {
            MatchCountText.Text = $"Error: {ex.Message}";
            MatchesListBox.ItemsSource = null;
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        PatternTextBox.Clear();
        InputTextBox.Clear();
        MatchCountText.Text = "";
        MatchesListBox.ItemsSource = null;
    }
}
