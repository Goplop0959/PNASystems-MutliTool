using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class HashTool : UserControl
{
    public HashTool()
    {
        InitializeComponent();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text;
            if (string.IsNullOrEmpty(input))
            {
                OutputTextBox.Text = "Please enter text to hash.";
                OutputLowerTextBox.Clear();
                return;
            }

            var bytes = Encoding.UTF8.GetBytes(input);
            var algorithm = (AlgorithmCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "SHA-256";

            byte[] hashBytes = algorithm switch
            {
                "MD5" => MD5.HashData(bytes),
                "SHA-1" => SHA1.HashData(bytes),
                "SHA-256" => SHA256.HashData(bytes),
                "SHA-512" => SHA512.HashData(bytes),
                _ => SHA256.HashData(bytes)
            };

            var hashUpper = ConvertToHex(hashBytes, true);
            var hashLower = ConvertToHex(hashBytes, false);

            OutputTextBox.Text = hashUpper;
            OutputLowerTextBox.Text = hashLower;
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
            OutputLowerTextBox.Clear();
        }
    }

    private static string ConvertToHex(byte[] hash, bool upper)
    {
        var format = upper ? "X2" : "x2";
        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
        {
            sb.Append(b.ToString(format));
        }
        return sb.ToString();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
        OutputLowerTextBox.Clear();
    }
}
