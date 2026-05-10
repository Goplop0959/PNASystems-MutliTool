using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class FernetTool : UserControl
{
    public FernetTool()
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

            var keyBytes = ParseFernetKey(KeyBox.Text);
            var signingKey = keyBytes[..16];
            var encryptionKey = keyBytes[16..32];

            var plainBytes = Encoding.UTF8.GetBytes(plaintext);
            var iv = RandomNumberGenerator.GetBytes(16);

            using var aes = Aes.Create();
            aes.Key = encryptionKey;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var encryptor = aes.CreateEncryptor();
            var ciphertext = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            var timestamp = BitConverter.GetBytes(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            if (BitConverter.IsLittleEndian) Array.Reverse(timestamp);

            var tokenBytes = new List<byte>();
            tokenBytes.Add(0x80);
            tokenBytes.AddRange(timestamp);
            tokenBytes.AddRange(iv);
            tokenBytes.AddRange(ciphertext);

            using var hmac = new HMACSHA256(signingKey);
            var hmacResult = hmac.ComputeHash([.. tokenBytes]);
            tokenBytes.AddRange(hmacResult);

            OutputTextBox.Text = UrlSafeBase64Encode([.. tokenBytes]);
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Fernet Encrypt"); }
    }

    private void DecryptButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var token = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(token))
            {
                ErrorHelper.ShowWarning("Please enter a Fernet token to decrypt.");
                return;
            }

            var keyBytes = ParseFernetKey(KeyBox.Text);
            var signingKey = keyBytes[..16];
            var encryptionKey = keyBytes[16..32];

            var tokenBytes = UrlSafeBase64Decode(token);
            if (tokenBytes.Length < 57)
            {
                ErrorHelper.ShowWarning("Invalid Fernet token (too short).");
                return;
            }

            var version = tokenBytes[0];
            if (version != 0x80)
            {
                ErrorHelper.ShowWarning("Unsupported Fernet version.");
                return;
            }

            var hmacSignature = tokenBytes[^32..];
            var hmacData = tokenBytes[..^32];

            using var hmac = new HMACSHA256(signingKey);
            var computedHmac = hmac.ComputeHash(hmacData);
            if (!CryptographicOperations.FixedTimeEquals(hmacSignature, computedHmac))
            {
                ErrorHelper.ShowWarning("Invalid HMAC signature. Token may be corrupted or key is wrong.");
                return;
            }

            var timestampBytes = tokenBytes[1..9];
            if (BitConverter.IsLittleEndian) Array.Reverse(timestampBytes);
            var timestamp = BitConverter.ToInt64(timestampBytes, 0);

            var iv = tokenBytes[9..25];
            var ciphertext = tokenBytes[25..^32];

            using var aes = Aes.Create();
            aes.Key = encryptionKey;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var decryptor = aes.CreateDecryptor();
            var plainBytes = decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length);
            var plaintext = Encoding.UTF8.GetString(plainBytes);

            var timeStr = DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            OutputTextBox.Text = $"{plaintext}\n---\nDecrypted at UTC: {timeStr}";
        }
        catch (CryptographicException)
        {
            ErrorHelper.ShowWarning("Decryption failed. Wrong key or corrupted token.");
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Fernet Decrypt"); }
    }

    private void GenerateKeyButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var key = RandomNumberGenerator.GetBytes(32);
            KeyBox.Text = UrlSafeBase64Encode(key);
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Generate Fernet Key"); }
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

            var salt = Encoding.UTF8.GetBytes("FernetKeySalt");
            using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var key = deriveBytes.GetBytes(32);
            KeyBox.Text = UrlSafeBase64Encode(key);

            ErrorHelper.ShowMessage("Fernet key generated from password.");
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Key from Password"); }
    }

    private static byte[] ParseFernetKey(string keyBase64)
    {
        if (string.IsNullOrWhiteSpace(keyBase64))
        {
            var key = RandomNumberGenerator.GetBytes(32);
            return key;
        }
        return UrlSafeBase64Decode(keyBase64.Trim());
    }

    private static string UrlSafeBase64Encode(byte[] data)
    {
        return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    private static byte[] UrlSafeBase64Decode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }
        return Convert.FromBase64String(padded);
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        OutputTextBox.Clear();
        KeyBox.Clear();
        PasswordBox.Clear();
    }
}
