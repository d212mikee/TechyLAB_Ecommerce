using System.Configuration;
using DomainLayer;
using DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using LogicLayer;

namespace TechyLAB_project
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var serviceProvider = ConfigureServices();

            var mainForm = serviceProvider.GetRequiredService<Form1>();
            Application.Run(mainForm);
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
            services.AddSingleton<IConfiguration>(configuration);

            services.AddSingleton<IstoreData, StoreDAL>();
            services.AddSingleton<IstoreManagement, StoreManagement>();


            services.AddTransient<Form1>();

            return services.BuildServiceProvider();
        }
    }
}