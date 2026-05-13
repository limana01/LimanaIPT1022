using System.Windows;
using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.Queries;
using Framework;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SajorWPF.Services;
using SajorWPF.Stores;
using SajorWPF.ViewModels;
using SajorWPF.Views;

namespace SajorWPF
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider = null!;

        private async void Application_Startup(object sender, StartupEventArgs e)
        {
            var services = new ServiceCollection();

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
            services.AddSingleton<IConfiguration>(config);

            services.AddSingleton<Repository>();
            services.AddSingleton<DatabaseAutoSetup>();

            services.AddTransient<ICreateCommand, CreateCommand>();
            services.AddTransient<IUpdateCommand, UpdateCommand>();
            services.AddTransient<IDeleteCommand, DeleteCommand>();
            services.AddTransient<IGetAllProduct, GetAllProduct>();
            services.AddTransient<IReadProductById, ReadProductById>();

            services.AddSingleton<NavigationStore>();

            services.AddTransient<HomeViewModel>(sp => new HomeViewModel(
                new NavigationService<AddProductViewModel>(
                    sp.GetRequiredService<NavigationStore>(),
                    () => sp.GetRequiredService<AddProductViewModel>()
                )
            ));

            services.AddTransient<AddProductViewModel>(sp => new AddProductViewModel(
                sp.GetRequiredService<ICreateCommand>(),
                sp.GetRequiredService<IGetAllProduct>(),
                sp.GetRequiredService<IUpdateCommand>(),
                sp.GetRequiredService<IDeleteCommand>(),
                new NavigationService<HomeViewModel>(
                    sp.GetRequiredService<NavigationStore>(),
                    () => sp.GetRequiredService<HomeViewModel>()
                )
            ));

            services.AddSingleton<MainViewModel>(sp => new MainViewModel(
                sp.GetRequiredService<NavigationStore>()
            ));

            services.AddSingleton<MainView>(sp =>
            {
                var window = new MainView();
                window.DataContext = sp.GetRequiredService<MainViewModel>();
                return window;
            });

            _serviceProvider = services.BuildServiceProvider();

            // Wait for DB setup BEFORE showing the window
            try
            {
                var dbSetup = _serviceProvider.GetRequiredService<DatabaseAutoSetup>();
                await dbSetup.EnsureDatabaseSetupAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database setup failed:\n{ex.Message}",
                    "DB Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            var navStore = _serviceProvider.GetRequiredService<NavigationStore>();
            navStore.CurrentViewModel = _serviceProvider.GetRequiredService<HomeViewModel>();

            var mainWindow = _serviceProvider.GetRequiredService<MainView>();
            mainWindow.Show();
        }
    }
}
