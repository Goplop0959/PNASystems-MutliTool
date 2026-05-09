using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class NumberBaseTool : UserControl
{
    public NumberBaseTool()
    {
        InitializeComponent();
    }

    private void ConvertButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter a number.";
                return;
            }

            var fromBase = GetBaseFromCombo(FromBaseCombo);
            var toBase = GetBaseFromCombo(ToBaseCombo);

            var value = Convert.ToInt64(input, fromBase);
            var result = Convert.ToString(value, toBase).ToUpperInvariant();

            var prefix = toBase switch
            {
                2 => "0b",
                8 => "0o",
                16 => "0x",
                _ => ""
            };

            OutputTextBox.Text = prefix + result;
        }
        catch (OverflowException)
        {
            OutputTextBox.Text = "Error: Number too large.";
        }
        catch (FormatException)
        {
            OutputTextBox.Text = "Error: Invalid number for the selected base.";
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private static int GetBaseFromCombo(ComboBox combo)
    {
        return (combo.SelectedItem as ComboBoxItem)?.Content?.ToString() switch
        {
            string s when s.Contains("2") => 2,
            string s when s.Contains("8") => 8,
            string s when s.Contains("10") => 10,
            string s when s.Contains("16") => 16,
            _ => 10
        };
    }

    private void RandomButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(RandomMinTextBox.Text, out var min) ||
                !int.TryParse(RandomMaxTextBox.Text, out var max) ||
                !int.TryParse(RandomCountTextBox.Text, out var count))
            {
                RandomOutputTextBox.Text = "Invalid input. Enter valid integers.";
                return;
            }

            if (min > max)
            {
                RandomOutputTextBox.Text = "Min must be less than or equal to Max.";
                return;
            }

            if (count < 1 || count > 1000)
            {
                RandomOutputTextBox.Text = "Count must be between 1 and 1000.";
                return;
            }

            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            var sb = new StringBuilder();
            var range = (long)max - min + 1;

            for (int i = 0; i < count; i++)
            {
                var bytes = new byte[8];
                rng.GetBytes(bytes);
                var rand = BitConverter.ToUInt64(bytes, 0);
                var value = min + (int)(rand % (ulong)range);
                sb.AppendLine(value.ToString());
            }

            RandomOutputTextBox.Text = sb.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            RandomOutputTextBox.Text = $"Error: {ex.Message}";
        }
    }
}
