using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class AesEncryptionTool : UserControl
{
    public AesEncryptionTool()
    {
        InitializeComponent();
    }

    private void EncryptButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var plaintext = InputTextBox.Text;
            if (string.IsNullOrEmpty(plaintext))
            {
                ErrorHelper.ShowWarning("Please enter text to encrypt.");
                return;
            }

            var key = ParseHexKey(KeyTextBox.Text, 32);
            var iv = ParseHexKey(IvTextBox.Text, 16);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(plaintext);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            OutputTextBox.Text = Convert.ToBase64String(cipherBytes);
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "AES Encrypt"); }
    }

    private void DecryptButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var ciphertext = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(ciphertext))
            {
                ErrorHelper.ShowWarning("Please enter ciphertext (Base64) to decrypt.");
                return;
            }

            var key = ParseHexKey(KeyTextBox.Text, 32);
            var iv = ParseHexKey(IvTextBox.Text, 16);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var decryptor = aes.CreateDecryptor();
            var cipherBytes = Convert.FromBase64String(ciphertext);
            var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            OutputTextBox.Text = Encoding.UTF8.GetString(plainBytes);
        }
        catch (CryptographicException)
        {
            ErrorHelper.ShowWarning("Decryption failed. Check your key, IV, and ciphertext.");
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "AES Decrypt"); }
    }

    private void GenerateKeyIvButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var aes = Aes.Create();
            aes.KeySize = 256;
            aes.GenerateKey();
            aes.GenerateIV();

            KeyTextBox.Text = Convert.ToHexString(aes.Key);
            IvTextBox.Text = Convert.ToHexString(aes.IV);
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Generate Key/IV"); }
    }

    private void KeyFromPasswordButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var password = PasswordBox.Text;
            if (string.IsNullOrEmpty(password))
            {
                ErrorHelper.ShowWarning("Please enter a password.");
                return;
            }

            var salt = Encoding.UTF8.GetBytes(SaltBox.Text.Trim());
            using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var key = deriveBytes.GetBytes(32);
            var iv = deriveBytes.GetBytes(16);

            KeyTextBox.Text = Convert.ToHexString(key);
            IvTextBox.Text = Convert.ToHexString(iv);

            ErrorHelper.ShowMessage("Key and IV generated from password and copied to the fields above.");
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Key from Password"); }
    }

    private static byte[] ParseHexKey(string hex, int expectedBytes)
    {
        hex = hex?.Trim().Replace(" ", "").Replace("-", "") ?? "";
        if (hex.Length == 0)
        {
            using var aes = Aes.Create();
            aes.KeySize = expectedBytes * 8;
            aes.GenerateKey();
            return aes.Key;
        }
        if (hex.Length != expectedBytes * 2)
            throw new ArgumentException($"Key must be {expectedBytes * 2} hex characters ({expectedBytes} bytes).");
        return Convert.FromHexString(hex);
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
        KeyTextBox.Clear();
        IvTextBox.Clear();
        PasswordBox.Clear();
    }
}
