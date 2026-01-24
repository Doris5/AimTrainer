using AimTrainer.App.Bootstrap;
using Serilog;
using System.Windows;

namespace AimTrainer.App;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private AppBootstrapper? _bootstrapper;

    protected override async void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            Log.Fatal(args.ExceptionObject as Exception, "Unhandled exception (AppDomain)");
        };

        DispatcherUnhandledException += (_, args) =>
        {
            Log.Fatal(args.Exception, "Unhandled exception (Dispatcher)");
            args.Handled = true;
        };

        base.OnStartup(e);

        _bootstrapper = new AppBootstrapper();
        await _bootstrapper.StartAsync();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_bootstrapper is not null)
            await _bootstrapper.DisposeAsync();

        base.OnExit(e);
    }
}
