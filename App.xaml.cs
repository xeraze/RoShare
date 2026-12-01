using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace RoShare;

public partial class App : Application
{
    private static string LogPath => Path.Combine(AppContext.BaseDirectory, "RoShare_crash.log");

    private static void Log(string message, Exception? ex = null)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
            if (ex != null) sb.AppendLine(ex.ToString());
            sb.AppendLine(new string('-', 72));
            File.AppendAllText(LogPath, sb.ToString(), Encoding.UTF8);
        }
        catch { }
    }

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        try
        {
            Log("START");
            Log($"BaseDirectory={AppContext.BaseDirectory}");
            Log($"WorkingDirectory={Environment.CurrentDirectory}");
            Log($"OS={Environment.OSVersion}");
            Log($".NET={Environment.Version}");

            var main = new MainWindow();
            MainWindow = main;
            main.Show();
            main.Activate();

            Log("MainWindow shown.");
        }
        catch (Exception ex)
        {
            Log("FATAL STARTUP ERROR", ex);
            MessageBox.Show(
                $"RoShare не смог запустить интерфейс.\n\nЛог:\n{LogPath}\n\n{ex.Message}",
                "RoShare — ошибка запуска",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    private void Application_DispatcherUnhandledException(
        object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log("UNHANDLED WPF EXCEPTION", e.Exception);

        MessageBox.Show(
            $"Произошла ошибка RoShare.\n\nЛог:\n{LogPath}\n\n{e.Exception.Message}",
            "RoShare — ошибка",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
    }

    private void Application_Exit(object sender, ExitEventArgs e)
    {
        Log($"EXIT code={e.ApplicationExitCode}");
    }
}
