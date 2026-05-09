using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class PasswordTool : UserControl
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits = "0123456789";
    private const string Symbols = "!@#$%^&*()-_=+[]{}|;:',.<>?/`~";
    private const string Ambiguous = "il1Lo0O";

    public PasswordTool()
    {
        InitializeComponent();
        LengthSlider.ValueChanged += (s, e) =>
        {
            LengthLabel.Text = ((int)e.NewValue).ToString();
        };
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(CountTextBox.Text, out var count) || count < 1 || count > 100)
            {
                OutputTextBox.Text = "Please enter a count between 1 and 100.";
                return;
            }

            var length = (int)LengthSlider.Value;
            var sb = new StringBuilder();

            for (int i = 0; i < count; i++)
            {
                sb.AppendLine(GeneratePassword(length));
            }

            OutputTextBox.Text = sb.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private string GeneratePassword(int length)
    {
        var charSet = new StringBuilder();

        if (UpperCheck.IsChecked == true) charSet.Append(Upper);
        if (LowerCheck.IsChecked == true) charSet.Append(Lower);
        if (DigitsCheck.IsChecked == true) charSet.Append(Digits);
        if (SymbolsCheck.IsChecked == true) charSet.Append(Symbols);
        if (AmbiguousCheck.IsChecked == false && charSet.Length > 0)
        {
            foreach (var c in Ambiguous)
            {
                var idx = charSet.ToString().IndexOf(c);
                if (idx >= 0) charSet.Remove(idx, 1);
            }
        }

        if (charSet.Length == 0)
        {
            return "Select at least one character set.";
        }

        var chars = charSet.ToString();
        var result = new char[length];
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[length * 4];

        rng.GetBytes(bytes);

        for (int i = 0; i < length; i++)
        {
            var idx = BitConverter.ToUInt32(bytes, i * 4) % (uint)chars.Length;
            result[i] = chars[(int)idx];
        }

        return new string(result);
    }

    private async void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(OutputTextBox.Text))
        {
            try
            {
                Clipboard.SetText(OutputTextBox.Text);
            }
            catch
            {
                await Task.Delay(100);
                try { Clipboard.SetText(OutputTextBox.Text); } catch { }
            }
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Clear();
    }
}
