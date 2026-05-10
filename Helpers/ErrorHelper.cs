using System.Text;
using System.Windows;

namespace PNASystems_MutliTool.Helpers;

public static class ErrorHelper
{
    public static void Show(Exception ex, string context = "")
    {
        var title = string.IsNullOrEmpty(context) ? "Error" : $"Error - {context}";
        var msg = new StringBuilder();
        msg.AppendLine($"An error occurred.");
        msg.AppendLine();

        var current = ex;
        var depth = 0;
        while (current != null && depth < 5)
        {
            msg.AppendLine($"[{current.GetType().Name}] {current.Message}");
            if (!string.IsNullOrEmpty(current.StackTrace))
            {
                var lines = current.StackTrace.Split('\n');
                foreach (var line in lines.Take(8))
                {
                    msg.AppendLine($"  {line.Trim()}");
                }
            }
            current = current.InnerException;
            if (current != null) msg.AppendLine();
            depth++;
        }

        var fullText = msg.ToString();
        var result = MessageBox.Show(
            fullText + "\n\nPress Yes to copy this error to clipboard.",
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Error);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                Clipboard.SetText(fullText);
            }
            catch
            {
                MessageBox.Show("Failed to copy to clipboard.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public static void ShowMessage(string message, string title = "Information")
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static void ShowWarning(string message, string title = "Warning")
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
