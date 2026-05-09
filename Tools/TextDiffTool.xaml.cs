using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class TextDiffTool : UserControl
{
    public TextDiffTool()
    {
        InitializeComponent();
    }

    private void CompareButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var original = OriginalTextBox.Text ?? "";
            var modified = ModifiedTextBox.Text ?? "";

            var origLines = original.Split('\n');
            var modLines = modified.Split('\n');

            var sb = new StringBuilder();
            var added = 0;
            var removed = 0;
            var maxLen = Math.Max(origLines.Length, modLines.Length);

            for (int i = 0; i < maxLen; i++)
            {
                var orig = i < origLines.Length ? origLines[i].TrimEnd('\r') : "";
                var mod = i < modLines.Length ? modLines[i].TrimEnd('\r') : "";

                if (orig != mod)
                {
                    if (i < origLines.Length && string.IsNullOrEmpty(mod))
                    {
                        sb.AppendLine($"- {orig}");
                        removed++;
                    }
                    else if (string.IsNullOrEmpty(orig) && !string.IsNullOrEmpty(mod))
                    {
                        sb.AppendLine($"+ {mod}");
                        added++;
                    }
                    else if (orig != mod)
                    {
                        if (!string.IsNullOrEmpty(orig))
                        {
                            sb.AppendLine($"- {orig}");
                            removed++;
                        }
                        if (!string.IsNullOrEmpty(mod))
                        {
                            sb.AppendLine($"+ {mod}");
                            added++;
                        }
                    }
                }
                else
                {
                    sb.AppendLine($"  {orig}");
                }
            }

            DiffOutputTextBox.Text = sb.ToString().TrimEnd();
            DiffSummaryText.Text = $"{added} addition(s), {removed} removal(s), {maxLen} line(s)";
        }
        catch (Exception ex)
        {
            DiffOutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private void SwapButton_Click(object sender, RoutedEventArgs e)
    {
        var temp = OriginalTextBox.Text;
        OriginalTextBox.Text = ModifiedTextBox.Text;
        ModifiedTextBox.Text = temp;
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        OriginalTextBox.Clear();
        ModifiedTextBox.Clear();
        DiffOutputTextBox.Clear();
        DiffSummaryText.Text = "";
    }
}
