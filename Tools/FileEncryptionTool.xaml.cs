using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class FileEncryptionTool : UserControl
{
    public FileEncryptionTool()
    {
        InitializeComponent();
    }

    private void BrowseInput_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Select file to encrypt/decrypt" };
        if (dialog.ShowDialog() == true)
        {
            FilePathBox.Text = dialog.FileName;
            if (string.IsNullOrEmpty(OutputPathBox.Text))
            {
                OutputPathBox.Text = dialog.FileName + ".enc";
            }
        }
    }

    private void BrowseOutput_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Title = "Save output as" };
        if (dialog.ShowDialog() == true)
        {
            OutputPathBox.Text = dialog.FileName;
        }
    }

    private async void EncryptFile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = FilePathBox.Text;
            var output = OutputPathBox.Text;
            var password = PasswordBox.Text;

            if (string.IsNullOrEmpty(input) || !File.Exists(input))
            {
                ErrorHelper.ShowWarning("Please select a valid input file.");
                return;
            }
            if (string.IsNullOrEmpty(output))
            {
                ErrorHelper.ShowWarning("Please specify an output file path.");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                ErrorHelper.ShowWarning("Please enter an encryption password.");
                return;
            }

            ProgressBar.Visibility = Visibility.Visible;
            StatusText.Text = "Encrypting...";

            await Task.Run(() =>
            {
                var salt = RandomNumberGenerator.GetBytes(16);
                using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
                var key = deriveBytes.GetBytes(32);
                var iv = deriveBytes.GetBytes(16);

                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;
                aes.Padding = PaddingMode.PKCS7;
                aes.Mode = CipherMode.CBC;

                using var inputStream = File.OpenRead(input);
                using var outputStream = File.Create(output);
                outputStream.Write(salt, 0, salt.Length);
                outputStream.Write(iv, 0, iv.Length);
                using var cryptoStream = new CryptoStream(outputStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
                inputStream.CopyTo(cryptoStream);
            });

            StatusText.Text = $"Encrypted: {output}";
            ErrorHelper.ShowMessage("File encrypted successfully.");
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "File Encrypt"); }
        finally { ProgressBar.Visibility = Visibility.Collapsed; }
    }

    private async void DecryptFile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = FilePathBox.Text;
            var output = OutputPathBox.Text;
            var password = PasswordBox.Text;

            if (string.IsNullOrEmpty(input) || !File.Exists(input))
            {
                ErrorHelper.ShowWarning("Please select a valid input file.");
                return;
            }
            if (string.IsNullOrEmpty(output))
            {
                ErrorHelper.ShowWarning("Please specify an output file path.");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                ErrorHelper.ShowWarning("Please enter the decryption password.");
                return;
            }

            ProgressBar.Visibility = Visibility.Visible;
            StatusText.Text = "Decrypting...";

            await Task.Run(() =>
            {
                using var inputStream = File.OpenRead(input);
                var salt = new byte[16];
                var iv = new byte[16];
                inputStream.Read(salt, 0, 16);
                inputStream.Read(iv, 0, 16);

                using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
                var key = deriveBytes.GetBytes(32);

                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;
                aes.Padding = PaddingMode.PKCS7;
                aes.Mode = CipherMode.CBC;

                using var outputStream = File.Create(output);
                using var cryptoStream = new CryptoStream(inputStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
                cryptoStream.CopyTo(outputStream);
            });

            StatusText.Text = $"Decrypted: {output}";
            ErrorHelper.ShowMessage("File decrypted successfully.");
        }
        catch (CryptographicException)
        {
            ErrorHelper.ShowWarning("Decryption failed. Wrong password or corrupted file.");
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "File Decrypt"); }
        finally { ProgressBar.Visibility = Visibility.Collapsed; }
    }
}
