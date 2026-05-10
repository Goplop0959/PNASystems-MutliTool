using System.Text;
using System.Windows;
using System.Windows.Controls;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class DataSizeTool : UserControl
{
    private static readonly (string Label, double Bits)[] Units =
    [
        ("Bit", 1),
        ("Byte", 8),
        ("Kilobit", 1000),
        ("Kilobyte", 8000),
        ("Megabit", 1_000_000),
        ("Megabyte", 8_000_000),
        ("Gigabit", 1_000_000_000),
        ("Gigabyte", 8_000_000_000),
        ("Terabit", 1_000_000_000_000),
        ("Terabyte", 8_000_000_000_000),
        ("Petabit", 1_000_000_000_000_000),
        ("Petabyte", 8_000_000_000_000_000),
        ("Exabit", 1e18),
        ("Exabyte", 8e18),
        ("Zettabit", 1e21),
        ("Zettabyte", 8e21),
        ("Yottabit", 1e24),
        ("Yottabyte", 8e24),
    ];

    public DataSizeTool()
    {
        InitializeComponent();
    }

    private void ConvertButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputValueBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                ErrorHelper.ShowWarning("Please enter a value.");
                return;
            }

            if (!double.TryParse(input, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var value))
            {
                ErrorHelper.ShowWarning("Invalid numeric value.");
                return;
            }

            var fromIdx = FromUnitCombo.SelectedIndex;
            var toIdx = ToUnitCombo.SelectedIndex;

            if (fromIdx < 0) fromIdx = 14;
            if (toIdx < 0) toIdx = 7;

            var fromBits = Units[fromIdx].Bits;
            var toBits = Units[toIdx].Bits;

            var totalBits = value * fromBits;
            var result = totalBits / toBits;

            var fromUnit = Units[fromIdx].Label;
            var toUnit = Units[toIdx].Label;

            OutputTextBox.Text = $"{result:G} {toUnit}";

            var sb = new StringBuilder();
            sb.AppendLine($"{value} {fromUnit} = {totalBits:G} bits");
            sb.AppendLine($"= {result:G} {toUnit}");
            foreach (var unit in Units)
            {
                if (unit.Bits != fromBits && unit.Bits != toBits)
                {
                    var conv = totalBits / unit.Bits;
                    if (conv >= 0.001 && conv < 1_000_000_000_000_000)
                    {
                        sb.AppendLine($"  = {conv:G} {unit.Label}");
                    }
                }
            }
            DetailText.Text = sb.ToString().TrimEnd();
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Convert"); }
    }

    private void SwapButton_Click(object sender, RoutedEventArgs e)
    {
        var temp = FromUnitCombo.SelectedIndex;
        FromUnitCombo.SelectedIndex = ToUnitCombo.SelectedIndex;
        ToUnitCombo.SelectedIndex = temp;

        var tempVal = InputValueBox.Text;
        InputValueBox.Text = OutputTextBox.Text.Length > 0
            ? OutputTextBox.Text.Split(' ')[0]
            : tempVal;
        OutputTextBox.Clear();
        DetailText.Text = "";
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputValueBox.Clear();
        OutputTextBox.Clear();
        DetailText.Text = "";
    }
}
