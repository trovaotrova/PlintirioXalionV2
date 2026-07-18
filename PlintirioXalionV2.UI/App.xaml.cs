using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PlintirioXalionV2.Data.Repositories;
using PlintirioXalionV2.Services.Implementations;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Printing;
using PlintirioXalionV2.UI.Services;
using PlintirioXalionV2.UI.ViewModels;
using PlintirioXalionV2.UI.Views;


namespace PlintirioXalionV2.UI;

public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        var builder = Host.CreateApplicationBuilder();

        ConfigureServices(builder.Services);

        _host = builder.Build();
    }

    private static void ConfigureServices(
        IServiceCollection services)
    {
        services.AddTransient<
    IDashboardRepository,
    DashboardRepository>();

        services.AddTransient<
            IDashboardService,
            DashboardService>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<EkkremeisMetriseisViewModel>();
        services.AddTransient<IstorikoViewModel>();
        services.AddTransient<NeaKatagrafiViewModel>();
        services.AddTransient<NeaKatagrafiWindow>();

        // Καταχωρήσεις
        services.AddTransient<
            IKatagrafiRepository,
            KatagrafiRepository>();

        services.AddTransient<
            IKatagrafiService,
            KatagrafiService>();
        // Data
        services.AddTransient<IPelatisRepository, PelatisRepository>();

        // Services
        services.AddTransient<IPelatisService, PelatisService>();

        // Windows
        services.AddSingleton<MainWindow>();

        services.AddSingleton<INavigationService, NavigationService>();

        services.AddTransient<PelatesViewModel>();
        services.AddTransient<DromologioViewModel>();
        services.AddSingleton<MainViewModel>();
        services.AddTransient<KatagrafesViewModel>();
        services.AddSingleton<MainWindow>();
        services.AddTransient<
    IDromologioRepository,
    DromologioRepository>();

        services.AddTransient<
            IDromologioService,
            DromologioService>();

        services.AddTransient<
    IParaggeliaRepository,
    ParaggeliaRepository>();

        services.AddTransient<
            IParaggeliaService,
            ParaggeliaService>();


        // Εκτυπώσεις
        services.AddTransient<DromologioPrintService>();

        services.AddSingleton<
            IPrintPreviewService,
            PrintPreviewService>();
    }

    protected override async void OnStartup(
        StartupEventArgs e)
    {
        await _host.StartAsync();

        var mainWindow =
            _host.Services.GetRequiredService<MainWindow>();

        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(
        ExitEventArgs e)
    {
        await _host.StopAsync();

        _host.Dispose();

        base.OnExit(e);
    }
}