using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;
using PNASystems_MutliTool.Helpers;

namespace PNASystems_MutliTool.Tools;

public partial class MediaPlayerTool : UserControl
{
    private bool _isPlaying;
    private bool _isSeeking;
    private DispatcherTimer? _timer;

    public MediaPlayerTool()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += Timer_Tick;
    }

    private void OpenFile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select a media file",
                Filter = "Media Files|*.mp4;*.avi;*.mov;*.wmv;*.mkv;*.webm;*.mp3;*.wav;*.flac;*.ogg;*.wma;*.m4a;*.aac|All Files|*.*"
            };
            if (dialog.ShowDialog() == true)
            {
                FilePathBox.Text = dialog.FileName;
                FileNameLabel.Text = System.IO.Path.GetFileName(dialog.FileName);
                MediaPlayer.Source = new Uri(dialog.FileName);
                MediaPlayer.Play();
                _isPlaying = true;
                PlayPauseButton.Content = "⏸";
                _timer?.Start();
            }
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Open File"); }
    }

    private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (MediaPlayer.Source == null) return;
            if (_isPlaying)
            {
                MediaPlayer.Pause();
                PlayPauseButton.Content = "▶";
            }
            else
            {
                MediaPlayer.Play();
                PlayPauseButton.Content = "⏸";
            }
            _isPlaying = !_isPlaying;
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Play/Pause"); }
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            MediaPlayer.Stop();
            _isPlaying = false;
            PlayPauseButton.Content = "▶";
            PositionSlider.Value = 0;
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Stop"); }
    }

    private void RewindButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (MediaPlayer.NaturalDuration.HasTimeSpan)
            {
                var newPos = MediaPlayer.Position - TimeSpan.FromSeconds(10);
                if (newPos < TimeSpan.Zero) newPos = TimeSpan.Zero;
                MediaPlayer.Position = newPos;
            }
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Rewind"); }
    }

    private void FastForwardButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (MediaPlayer.NaturalDuration.HasTimeSpan)
            {
                var newPos = MediaPlayer.Position + TimeSpan.FromSeconds(10);
                if (newPos > MediaPlayer.NaturalDuration.TimeSpan)
                    newPos = MediaPlayer.NaturalDuration.TimeSpan;
                MediaPlayer.Position = newPos;
            }
        }
        catch (Exception ex) { ErrorHelper.Show(ex, "Fast Forward"); }
    }

    private void PositionSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        try
        {
            if (_isSeeking && MediaPlayer.NaturalDuration.HasTimeSpan)
            {
                var position = TimeSpan.FromSeconds(e.NewValue * MediaPlayer.NaturalDuration.TimeSpan.TotalSeconds);
                MediaPlayer.Position = position;
            }
        }
        catch { }
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        try
        {
            MediaPlayer.Volume = e.NewValue;
            VolumeLabel.Text = $"{(int)(e.NewValue * 100)}%";
        }
        catch { }
    }

    private void SpeedCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (SpeedCombo.SelectedItem is ComboBoxItem item &&
                double.TryParse(item.Content.ToString()?.Replace("x", ""), out var speed))
            {
                MediaPlayer.SpeedRatio = speed;
                UpdatePitchLabel();
            }
        }
        catch { }
    }

    private void PitchSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        try
        {
            UpdatePitchLabel();
        }
        catch { }
    }

    private void UpdatePitchLabel()
    {
        var speed = MediaPlayer.SpeedRatio;
        var pitch = PitchSlider.Value;
        var effectivePitch = speed * pitch;
        PitchLabel.Text = $"Speed: {speed:F2}x | Pitch: {pitch:F2}x | Eff: {effectivePitch:F2}x";
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        try
        {
            if (MediaPlayer.NaturalDuration.HasTimeSpan && !_isSeeking)
            {
                var total = MediaPlayer.NaturalDuration.TimeSpan;
                var current = MediaPlayer.Position;

                _isSeeking = true;
                PositionSlider.Value = total.TotalSeconds > 0 ? current.TotalSeconds / total.TotalSeconds : 0;
                _isSeeking = false;

                TimeLabel.Text = $"{current:mm\\:ss} / {total:mm\\:ss}";
            }
        }
        catch { }
    }

    private void MediaPlayer_MediaOpened(object sender, RoutedEventArgs e)
    {
        try
        {
            if (MediaPlayer.NaturalDuration.HasTimeSpan)
            {
                TimeLabel.Text = $"00:00 / {MediaPlayer.NaturalDuration.TimeSpan:mm\\:ss}";
            }
        }
        catch { }
    }

    private void MediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
    {
        _isPlaying = false;
        PlayPauseButton.Content = "▶";
        _timer?.Stop();
    }
}
