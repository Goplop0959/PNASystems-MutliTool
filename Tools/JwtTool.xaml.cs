using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class JwtTool : UserControl
{
    public JwtTool()
    {
        InitializeComponent();
    }

    private void DecodeButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                HeaderTextBox.Text = "Please enter a JWT token.";
                PayloadTextBox.Clear();
                SignatureTextBox.Clear();
                return;
            }

            var parts = input.Split('.');
            if (parts.Length < 3)
            {
                HeaderTextBox.Text = "Invalid JWT format. Expected: header.payload.signature";
                PayloadTextBox.Clear();
                SignatureTextBox.Clear();
                return;
            }

            var header = DecodeBase64Url(parts[0]);
            var payload = DecodeBase64Url(parts[1]);
            var signature = parts[2];

            try
            {
                using var hDoc = JsonDocument.Parse(header);
                using var hStream = new MemoryStream();
                using (var hWriter = new Utf8JsonWriter(hStream, new JsonWriterOptions { Indented = true }))
                {
                    hDoc.WriteTo(hWriter);
                }
                HeaderTextBox.Text = Encoding.UTF8.GetString(hStream.ToArray());
            }
            catch
            {
                HeaderTextBox.Text = header;
            }

            try
            {
                using var pDoc = JsonDocument.Parse(payload);
                using var pStream = new MemoryStream();
                using (var pWriter = new Utf8JsonWriter(pStream, new JsonWriterOptions { Indented = true }))
                {
                    pDoc.WriteTo(pWriter);
                }
                PayloadTextBox.Text = Encoding.UTF8.GetString(pStream.ToArray());
            }
            catch
            {
                PayloadTextBox.Text = payload;
            }

            SignatureTextBox.Text = signature;
        }
        catch (Exception ex)
        {
            HeaderTextBox.Text = $"Error: {ex.Message}";
            PayloadTextBox.Clear();
            SignatureTextBox.Clear();
        }
    }

    private static string DecodeBase64Url(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }

        var bytes = Convert.FromBase64String(padded);
        return Encoding.UTF8.GetString(bytes);
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        HeaderTextBox.Clear();
        PayloadTextBox.Clear();
        SignatureTextBox.Clear();
    }
}
