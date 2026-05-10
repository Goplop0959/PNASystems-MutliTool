using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class SciNotationTool : UserControl
{
    public SciNotationTool()
    {
        InitializeComponent();
    }

    private void ToFullNumber_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                ErrorHelper.ShowWarning("Please enter a number.");
                return;
            }

            input = input.Replace("×", "").Replace("·", "").Replace(" ", "");
            input = Regex.Replace(input, @"[⁰¹²³⁴⁵⁶⁷⁸⁹⁻]", m => m.Value switch
            {
                "⁰" => "0", "¹" => "1", "²" => "2", "³" => "3", "⁴" => "4",
                "⁵" => "5", "⁶" => "6", "⁷" => "7", "⁸" => "8", "⁹" => "9",
                "⁻" => "-", _ => m.Value
            });

            if (input.Contains("10^"))
            {
                input = Regex.Replace(input, @"10\^(-?\d+)", "e$1");
            }

            if (double.TryParse(input, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var value))
            {
                OutputTextBox.Text = value.ToString("G", System.Globalization.CultureInfo.InvariantCulture);
            }
            else
            {
                ErrorHelper.ShowWarning($"Cannot parse '{input}' as a number.");
            }
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "To Full Number"); }
    }

    private void ToScientific_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                ErrorHelper.ShowWarning("Please enter a number.");
                return;
            }

            input = input.Replace(",", "");
            if (double.TryParse(input, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var value))
            {
                var sci = value.ToString("0.###################################################e0",
                    System.Globalization.CultureInfo.InvariantCulture);
                var parts = sci.Split('e');
                if (parts.Length == 2)
                {
                    var mantissa = parts[0];
                    var exponent = int.Parse(parts[1]);
                    var expStr = exponent < 0
                        ? $"⁻{FormatSuperscript(Math.Abs(exponent))}"
                        : FormatSuperscript(exponent);
                    OutputTextBox.Text = $"{mantissa} × 10{expStr}";
                }
                else
                {
                    OutputTextBox.Text = value.ToString("G", System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            else
            {
                ErrorHelper.ShowWarning($"Cannot parse '{input}' as a number.");
            }
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "To Scientific"); }
    }

    private static string FormatSuperscript(int num)
    {
        var digits = num.ToString();
        var sb = new System.Text.StringBuilder();
        foreach (var c in digits)
        {
            sb.Append(c switch
            {
                '0' => "⁰", '1' => "¹", '2' => "²", '3' => "³", '4' => "⁴",
                '5' => "⁵", '6' => "⁶", '7' => "⁷", '8' => "⁸", '9' => "⁹",
                _ => c.ToString()
            });
        }
        return sb.ToString();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
    }
}
