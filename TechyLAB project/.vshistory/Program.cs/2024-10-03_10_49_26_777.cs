using System.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
            Application.Run(new Form1());
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
            services.AddSingleton<IConfiguration>(configuration);

            services.AddSingleton<ITruckRepository, TruckDAL>();
            services.AddSingleton<ITruckManagement, TruckManagement>();

            services.AddSingleton<IemployeeRepository, EmployeeData>();
            services.AddSingleton<IemployeeManagement, EmployeeManagement>();

            services.AddSingleton<IProductRepository, ProductDAL>();

            services.AddTransient<MainForm>();

            return services.BuildServiceProvider();
        }
    }
}