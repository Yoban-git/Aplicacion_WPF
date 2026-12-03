using App_Escritorio1.Data;
using App_Escritorio1.Data.Repositories;
using App_Escritorio1.Services;
using App_Escritorio1.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace App_Escritorio1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var cadena = config.GetConnectionString("DefaultConnection")!;

            var services = new ServiceCollection();
            services.AddSingleton<IDbConnectionFactory>(new SqlConnectionFactory(cadena));
            services.AddTransient<IFacturaRepository, FacturaRepository>();
            services.AddSingleton<IExcelService, ExcelService>();
            services.AddTransient<FacturasViewModel>();
            services.AddTransient<MainWindow>();

            var provider = services.BuildServiceProvider();
            provider.GetRequiredService<MainWindow>().Show();
        }
    }

}
