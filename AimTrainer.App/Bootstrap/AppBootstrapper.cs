using AimTrainer.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AimTrainer.App.Bootstrap
{
    internal class AppBootstrapper : IAsyncDisposable
    {
        private readonly IHost _host;

        public AppBootstrapper()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices(ConfigureServices)
                .Build();
        }

        private static void ConfigureServices(HostBuilderContext context, IServiceCollection services)
        {
            // Views
            services.AddSingleton<MainWindow>();

            // ViewModels
            services.AddSingleton<MainWindowViewModel>();
        }

        public async Task StartAsync()
        {
            await _host.StartAsync();

            // Create and show main window from DI container
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await _host.StopAsync();
            }
            finally
            {
                _host.Dispose();
            }
        }
    }
}
