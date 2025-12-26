using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using InventoryManagement.Wpf.Data;
using InventoryManagement.Wpf.Services;
using InventoryManagement.Wpf.ViewModels;

namespace InventoryManagement.Wpf;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = default!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();

        services.AddSingleton<IConfiguration>(config);
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        services.AddSingleton<IInventoryRepository, InventoryRepository>();
        services.AddSingleton<IBolService, BolService>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<InventoryViewModel>();

        Services = services.BuildServiceProvider();
    }
}
