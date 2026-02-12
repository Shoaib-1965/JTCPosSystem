using System;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using JTC.POS.Core.Interfaces;
using JTC.POS.Core.Services;
using JTC.POS.Data.Context;
using JTC.POS.UI.ViewModels;

namespace JTC.POS.UI;

/// <summary>
/// Application entry point with Dependency Injection configuration
/// </summary>
public partial class App : Application
{
    private static IServiceProvider? _serviceProvider;
    
    public static IServiceProvider ServiceProvider => _serviceProvider ??
        throw new InvalidOperationException("Service provider not initialized");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File("logs/jtcpos-.log", 
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30)
            .CreateLogger();

        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Configure services
        var services = new ServiceCollection();
        ConfigureServices(services, configuration);

        _serviceProvider = services.BuildServiceProvider();

        // Ensure Database is created
        using (var scope = CreateScope())
        {
            try
            {
                var db = scope.ServiceProvider.GetRequiredService<JtcPosDbContext>();
                // db.Database.EnsureCreated(); // Moved inside DbInitializer
                JTC.POS.Core.Data.DbInitializer.Initialize(db);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to initialize database");
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        Log.Information("JTC POS System started");

        // Create and show the login window manually (after DI is configured)
        var loginWindow = new Views.LoginView();
        loginWindow.Show();
    }

    private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        services.AddSingleton<IConfiguration>(configuration);

        // Logging
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(dispose: true);
        });

        // Database Context
        services.AddDbContext<JtcPosDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        // Services (Order matters for dependencies)
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IRepairService, RepairService>();
        services.AddScoped<IPurchaseService, PurchaseService>();

        // ViewModels
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<SalesViewModel>();
        services.AddTransient<ProductsViewModel>();
        services.AddTransient<CustomersViewModel>();
        services.AddTransient<InventoryViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<SuppliersViewModel>();
        services.AddTransient<RepairsViewModel>();
        services.AddTransient<PurchasesViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("JTC POS System shutting down");
        Log.CloseAndFlush();
        base.OnExit(e);
    }

    /// <summary>
    /// Get service from DI container
    /// </summary>
    public static T GetService<T>() where T : class
    {
        return ServiceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// Create a new scope for scoped services
    /// </summary>
    public static IServiceScope CreateScope()
    {
        return ServiceProvider.CreateScope();
    }
}
