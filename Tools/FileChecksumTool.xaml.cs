using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace PNASystems_MutliTool.Tools;

public partial class FileChecksumTool : UserControl
{
    public FileChecksumTool()
    {
        InitializeComponent();
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select a file to compute its checksum",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            FilePathBox.Text = dialog.FileName;
        }
    }

    private async void ComputeButton_Click(object sender, RoutedEventArgs e)
    {
        var filePath = FilePathBox.Text;
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
        {
            HashOutputBox.Text = "Please select a valid file.";
            return;
        }

        var algorithmName = (AlgorithmCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "SHA-256";

        ComputeProgress.Visibility = Visibility.Visible;
        HashOutputBox.Text = "Computing...";

        try
        {
            var hash = await Task.Run(() => ComputeHash(filePath, algorithmName));
            HashOutputBox.Text = hash;
        }
        catch (Exception ex)
        {
            HashOutputBox.Text = $"Error: {ex.Message}";
        }
        finally
        {
            ComputeProgress.Visibility = Visibility.Collapsed;
        }
    }

    private static string ComputeHash(string filePath, string algorithm)
    {
        using var stream = File.OpenRead(filePath);
        byte[] hashBytes = algorithm switch
        {
            "MD5" => MD5.HashData(stream),
            "SHA-1" => SHA1.HashData(stream),
            "SHA-256" => SHA256.HashData(stream),
            "SHA-512" => SHA512.HashData(stream),
            _ => SHA256.HashData(stream)
        };

        var sb = new StringBuilder(hashBytes.Length * 2);
        foreach (var b in hashBytes)
        {
            sb.Append(b.ToString("x2"));
        }

        return $"{algorithm}: {sb.ToString()}";
    }
}
