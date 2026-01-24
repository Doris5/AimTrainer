using AimTrainer.App.Bootstrap;
using System.Configuration;
using System.Data;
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
