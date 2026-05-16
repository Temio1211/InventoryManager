using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using InventoryManager.Data;
using InventoryManager.Repositories;
using InventoryManager.Services;
using InventoryManager.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryManager
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            AppDbContext context = _serviceProvider.GetRequiredService<AppDbContext>();
            context.Database.EnsureCreated();

            MainVM mainVM = _serviceProvider.GetRequiredService<MainVM>();
            MainWindow mainWindow = new MainWindow();
            mainWindow.DataContext = mainVM;
            mainWindow.Show();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            services.AddSingleton<AppDbContext>();
            services.AddSingleton<ICategoryRepo, CategoryRepo>();
            services.AddSingleton<IProductRepo, ProductRepo>();
            services.AddSingleton<IMovementRepo, MovementRepo>();
            services.AddSingleton<IStockService, StockService>();
            services.AddTransient<MainVM>();
        }
    }
}