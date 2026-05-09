using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PNASystems_MutliTool.Tools;

public partial class ColorConverterTool : UserControl
{
    public ColorConverterTool()
    {
        InitializeComponent();
    }

    private void HexToRgbButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var hex = HexInputBox.Text?.Trim().TrimStart('#');
            if (string.IsNullOrEmpty(hex) || (hex.Length != 6 && hex.Length != 3))
            {
                HexToRgbOutput.Text = "Invalid hex. Use format: RRGGBB or RGB";
                return;
            }

            if (hex.Length == 3)
            {
                hex = new string(new[] { hex[0], hex[0], hex[1], hex[1], hex[2], hex[2] });
            }

            var r = Convert.ToByte(hex.Substring(0, 2), 16);
            var g = Convert.ToByte(hex.Substring(2, 2), 16);
            var b = Convert.ToByte(hex.Substring(4, 2), 16);

            HexToRgbOutput.Text = $"RGB({r}, {g}, {b})";
            UpdatePreview(Color.FromRgb(r, g, b), $"RGB({r}, {g}, {b})", $"#{hex.ToUpperInvariant()}");
        }
        catch (Exception ex)
        {
            HexToRgbOutput.Text = $"Error: {ex.Message}";
        }
    }

    private void RgbToHexButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!byte.TryParse(RInput.Text?.Trim(), out var r) ||
                !byte.TryParse(GInput.Text?.Trim(), out var g) ||
                !byte.TryParse(BInput.Text?.Trim(), out var b))
            {
                RgbToHexOutput.Text = "Invalid RGB values. Enter values 0-255.";
                return;
            }

            var hex = $"#{r:X2}{g:X2}{b:X2}";
            RgbToHexOutput.Text = hex;
            UpdatePreview(Color.FromRgb(r, g, b), $"RGB({r}, {g}, {b})", hex);
        }
        catch (Exception ex)
        {
            RgbToHexOutput.Text = $"Error: {ex.Message}";
        }
    }

    private void UpdatePreview(Color color, string rgb, string hex)
    {
        ColorPreviewBorder.Background = new SolidColorBrush(color);
        ColorInfoText.Text = $"{rgb} | {hex}";
    }
}
