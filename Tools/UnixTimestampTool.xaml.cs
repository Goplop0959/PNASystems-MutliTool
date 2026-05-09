using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class UnixTimestampTool : UserControl
{
    private static readonly DateTime UnixEpoch = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public UnixTimestampTool()
    {
        InitializeComponent();
        Loaded += (s, e) => RefreshTimestamp();
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshTimestamp();
    }

    private void RefreshTimestamp()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        CurrentTimestampBox.Text = now.ToString();
        CurrentDateText.Text = $"Local: {DateTimeOffset.FromUnixTimeSeconds(now).LocalDateTime:yyyy-MM-dd HH:mm:ss} | UTC: {DateTimeOffset.FromUnixTimeSeconds(now).UtcDateTime:yyyy-MM-dd HH:mm:ss}";
    }

    private void CopyTimestampButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(CurrentTimestampBox.Text))
        {
            try
            {
                Clipboard.SetText(CurrentTimestampBox.Text);
            }
            catch { }
        }
    }

    private void TimestampToDateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (long.TryParse(TimestampInputBox.Text?.Trim(), out var timestamp))
            {
                var dt = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                TimestampToDateOutput.Text = $"UTC: {dt.UtcDateTime:yyyy-MM-dd HH:mm:ss} | Local: {dt.LocalDateTime:yyyy-MM-dd HH:mm:ss}";
            }
            else if (long.TryParse(TimestampInputBox.Text?.Trim(), out var msTimestamp))
            {
                var dt = DateTimeOffset.FromUnixTimeMilliseconds(msTimestamp);
                TimestampToDateOutput.Text = $"UTC: {dt.UtcDateTime:yyyy-MM-dd HH:mm:ss} | Local: {dt.LocalDateTime:yyyy-MM-dd HH:mm:ss}";
            }
            else
            {
                TimestampToDateOutput.Text = "Invalid timestamp. Enter a valid UNIX timestamp (seconds since epoch).";
            }
        }
        catch (Exception ex)
        {
            TimestampToDateOutput.Text = $"Error: {ex.Message}";
        }
    }

    private void DateToTimestampButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DatePickerControl.SelectedDate == null)
            {
                DateToTimestampOutput.Text = "Please select a date.";
                return;
            }

            var date = DatePickerControl.SelectedDate.Value;
            var timeStr = TimeInputBox.Text?.Trim();
            if (!string.IsNullOrEmpty(timeStr) && TimeSpan.TryParse(timeStr, out var time))
            {
                date = date.Add(time);
            }

            var dt = new DateTimeOffset(date, TimeSpan.Zero);
            var timestamp = dt.ToUnixTimeSeconds();
            DateToTimestampOutput.Text = $"UNIX Timestamp: {timestamp}";
        }
        catch (Exception ex)
        {
            DateToTimestampOutput.Text = $"Error: {ex.Message}";
        }
    }
}
