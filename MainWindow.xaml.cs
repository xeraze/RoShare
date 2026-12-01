using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace RoShare;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => Log("MainWindow Loaded.");
        Closed += (_, _) => Log("MainWindow Closed.");
        ShowPage(DashboardPage);
    }

    private static void Log(string message, Exception? ex = null)
{
    try
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "RoShare_crash.log"
        );

        var details = ex == null
            ? ""
            : Environment.NewLine + ex.ToString();

        File.AppendAllText(
            path,
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{details}{Environment.NewLine}"
        );
    }
    catch
    {
        // Логирование не должно само ломать приложение.
    }
}

    private void ShowPage(System.Windows.UIElement page)
{
    DashboardPage.Visibility = Visibility.Collapsed;
    ExchangePage.Visibility = Visibility.Collapsed;
    TransactionsPage.Visibility = Visibility.Collapsed;
    SettingsPage.Visibility = Visibility.Collapsed;

    page.Visibility = Visibility.Visible;
}

    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(DashboardPage);
    }

    private void ExchangePage_Click(object sender, RoutedEventArgs e)
    {
        ExchangeTitle.Text = "Exchange Robux";
        ExchangeSubtitle.Text = "Enter an amount and continue with the exchange.";
        ShowPage(ExchangePage);
    }

    private void Transactions_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(TransactionsPage);
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        ShowPage(SettingsPage);
    }

    private void Buy_Click(object sender, RoutedEventArgs e)
    {
        ExchangeTitle.Text = "Buy Robux";
        ExchangeSubtitle.Text = "Choose the amount of Robux you want to buy.";
        ShowPage(ExchangePage);
    }

    private void Sell_Click(object sender, RoutedEventArgs e)
    {
        ExchangeTitle.Text = "Sell Robux";
        ExchangeSubtitle.Text = "Choose the amount of Robux you want to sell.";
        ShowPage(ExchangePage);
    }

    private async void RunExchange_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // The exchange action is a local visual demo; no account, wallet,
            // file system, or Windows state is modified.
            await Task.Delay(700);

            var bsod = new FakeBsodWindow
            {
                Owner = this
            };

            Hide();
            bsod.ShowDialog();
            Show();
            Activate();
        }
        catch (Exception ex)
        {
            Log("Exchange flow failed.", ex);
            Show();
        }
    }
}
