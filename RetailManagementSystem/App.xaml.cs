using Microsoft.Extensions.DependencyInjection;
using RetailManagementSystem.Interfaces;
using RetailManagementSystem.Repositories;
using RetailManagementSystem.ViewModels;
using System;
using System.Windows;

namespace RetailManagementSystem
{
    public partial class App : Application
    {
        public static IServiceProvider? _serviceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services= new ServiceCollection();
            ConfigureServices(services);

            // Enable binding error logging
            System.Diagnostics.PresentationTraceSources.DataBindingSource.Switch.Level = System.Diagnostics.SourceLevels.Critical;
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // Register Database context
            services.AddTransient<RetailDbContext>();

            // Unit of Work and Repositories
            services.AddTransient<IUnitOfWork, UnitOfWork>();

            // Register ViewModels 
            services.AddTransient<CustomerVM>();
            services.AddTransient<ProductVM>();
            services.AddTransient<OrderVM>();
            services.AddTransient<HomeVM>();
            services.AddSingleton<NavigationVM>();

            _serviceProvider = services.BuildServiceProvider();

        }

        public static T GetService<T>() where T : class
        {
            return _serviceProvider!.GetRequiredService<T>();
        }
    }
}