using System.Configuration;
using DomainLayer;
using DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using LogicLayer;
using DomainLayer.Interfaces;
using DataAccess.Respositories;
using LogicLayer.ManagementInterfaces;
using LogicLayer.Management;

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

            var mainForm = serviceProvider.GetRequiredService<EmployeeSignIn>();
            Application.Run(mainForm);
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)  // This is still useful if you want to add other configurations later
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "ConnectionStrings:DefaultConnection", "Server=mssqlstud.fhict.local;Database=dbi522617_individual;User Id=dbi522617_individual;Password=246810;" },
                    { "Logging:LogLevel:Default", "Information" },
                    { "Logging:LogLevel:Microsoft", "Warning" },
                    { "Logging:LogLevel:Microsoft.Hosting.Lifetime", "Information" }
                })
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            services.AddSingleton<IstoreData, StoreDAL>();
            services.AddSingleton<IstoreManagement, StoreManagement>();

            services.AddSingleton<IuserData, UserDAL>();
            services.AddSingleton<IuserManagement, UserManagement>();


            services.AddTransient<EmployeeSignIn>();
            services.AddTransient<Form1>();

            return services.BuildServiceProvider();
        }
    }
}