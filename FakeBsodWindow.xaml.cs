using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace RoShare;

public partial class FakeBsodWindow : Window
{
    private readonly DispatcherTimer timer;
    private readonly DateTime started = DateTime.UtcNow;
    private readonly TimeSpan duration = TimeSpan.FromMinutes(60);

    public FakeBsodWindow()
    {
        InitializeComponent();

        timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(250)
        };
        timer.Tick += Tick;
        Closed += (_, _) => timer.Stop();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Activate();
        Focus();
        Keyboard.Focus(this);
        timer.Start();
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Q &&
            Keyboard.Modifiers.HasFlag(ModifierKeys.Control) &&
            Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
        {
            e.Handled = true;
            Close();
        }
    }

    private void Tick(object? sender, EventArgs e)
    {
        var elapsed = DateTime.UtcNow - started;
        var left = duration - elapsed;

        if (left <= TimeSpan.Zero)
        {
            ProgressText.Text = "Collecting error information: 100%";
            CountdownText.Text = "Restarting...";
            timer.Stop();

            var closeTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };

            closeTimer.Tick += (_, _) =>
            {
                closeTimer.Stop();
                Close();
            };

            closeTimer.Start();
            return;
        }

        var percent = Math.Clamp(
            (int)(elapsed.TotalMilliseconds / duration.TotalMilliseconds * 100),
            0,
            99);

        ProgressText.Text = $"Collecting error information: {percent}%";
        CountdownText.Text =
            $"Restarting in {left.Hours:00}:{left.Minutes:00}:{left.Seconds:00}";
    }
}
