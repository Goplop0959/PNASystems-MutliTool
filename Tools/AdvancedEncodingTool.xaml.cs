using System.Text;
using System.Windows;
using System.Windows.Controls;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class AdvancedEncodingTool : UserControl
{
    public AdvancedEncodingTool()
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
                ErrorHelper.ShowWarning("Please enter text to encode.");
                return;
            }

            var bytes = Encoding.UTF8.GetBytes(input);
            var mode = (ModeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            OutputTextBox.Text = mode switch
            {
                "Base16 (Hex)" => ConvertToHexString(bytes),
                "Base32" => Base32Encode(bytes),
                "Base64" => Convert.ToBase64String(bytes),
                "Base85 (Ascii85)" => Ascii85Encode(bytes),
                _ => ""
            };
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Encode"); }
    }

    private void DecodeButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                ErrorHelper.ShowWarning("Please enter text to decode.");
                return;
            }

            var mode = (ModeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            byte[] bytes = mode switch
            {
                "Base16 (Hex)" => HexStringToBytes(input),
                "Base32" => Base32Decode(input),
                "Base64" => Convert.FromBase64String(input),
                "Base85 (Ascii85)" => Ascii85Decode(input),
                _ => []
            };

            OutputTextBox.Text = Encoding.UTF8.GetString(bytes);
        }
        catch (FormatException) { ErrorHelper.ShowWarning("Invalid encoded input format."); }
        catch (Exception ex) { ErrorHelper.Show(ex, "Decode"); }
    }

    private static string ConvertToHexString(byte[] bytes)
    {
        return Convert.ToHexString(bytes);
    }

    private static byte[] HexStringToBytes(string hex)
    {
        hex = hex.Replace(" ", "").Replace("-", "");
        if (hex.Length % 2 != 0) hex = "0" + hex;
        return Convert.FromHexString(hex);
    }

    private static string Base32Encode(byte[] bytes)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var sb = new StringBuilder();
        int i = 0, idx = 0, bitCount = 0;
        while (i < bytes.Length)
        {
            idx = (idx << 8) | (bytes[i] & 0xFF);
            bitCount += 8;
            i++;
            while (bitCount >= 5)
            {
                bitCount -= 5;
                sb.Append(alphabet[(idx >> bitCount) & 0x1F]);
                idx &= (1 << bitCount) - 1;
            }
        }
        if (bitCount > 0)
        {
            sb.Append(alphabet[(idx << (5 - bitCount)) & 0x1F]);
        }
        var padding = new[] { 0, 1, 3, 4, 6 }[bytes.Length % 5];
        for (int p = 0; p < padding; p++) sb.Append('=');
        return sb.ToString();
    }

    private static byte[] Base32Decode(string input)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        input = input.TrimEnd('=').ToUpperInvariant();
        var bytes = new List<byte>();
        int idx = 0, bitCount = 0;
        foreach (var c in input)
        {
            var val = alphabet.IndexOf(c);
            if (val < 0) throw new FormatException($"Invalid Base32 character: '{c}'");
            idx = (idx << 5) | val;
            bitCount += 5;
            if (bitCount >= 8)
            {
                bitCount -= 8;
                bytes.Add((byte)((idx >> bitCount) & 0xFF));
                idx &= (1 << bitCount) - 1;
            }
        }
        return [.. bytes];
    }

    private static string Ascii85Encode(byte[] bytes)
    {
        if (bytes.Length == 0) return "";
        var sb = new StringBuilder();
        sb.Append("<~");
        int i = 0;
        while (i < bytes.Length)
        {
            uint val = 0;
            int count = 0;
            for (int j = 0; j < 4 && i + j < bytes.Length; j++)
            {
                val = (val << 8) | bytes[i + j];
                count++;
            }
            if (count == 4 && val == 0)
            {
                sb.Append('z');
            }
            else if (count == 4)
            {
                if (val > 0xFFFFFFFF - 1) throw new OverflowException("Value out of range for Ascii85");
                for (int j = 4; j >= 0; j--)
                {
                    sb.Append((char)('!' + (val % 85)));
                    val /= 85;
                }
            }
            else
            {
                val <<= (4 - count) * 8;
                for (int j = count + 1; j >= 0; j--)
                {
                    sb.Append((char)('!' + (val % 85)));
                    val /= 85;
                }
            }
            i += count;
        }
        sb.Append("~>");
        return sb.ToString();
    }

    private static byte[] Ascii85Decode(string input)
    {
        input = input.Trim();
        if (input.StartsWith("<~")) input = input[2..];
        if (input.EndsWith("~>")) input = input[..^2];
        input = input.Replace(" ", "").Replace("\t", "").Replace("\n", "").Replace("\r", "");

        var bytes = new List<byte>();
        int i = 0;
        while (i < input.Length)
        {
            if (input[i] == 'z' || input[i] == 'Z')
            {
                bytes.AddRange(new byte[4]);
                i++;
            }
            else if (input[i] >= '!' && input[i] <= 'u')
            {
                uint val = 0;
                int count = 0;
                while (count < 5 && i < input.Length && input[i] >= '!' && input[i] <= 'u')
                {
                    val = val * 85 + (uint)(input[i] - '!');
                    i++;
                    count++;
                }
                if (count < 5)
                {
                    for (int j = count; j < 5; j++) val = val * 85 + 84;
                }
                for (int j = 3; j >= 0; j--)
                {
                    bytes.Add((byte)((val >> (j * 8)) & 0xFF));
                }
                if (count < 5) bytes.RemoveRange(bytes.Count - (5 - count), 5 - count);
            }
            else
            {
                i++;
            }
        }
        return [.. bytes];
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
    }
}
