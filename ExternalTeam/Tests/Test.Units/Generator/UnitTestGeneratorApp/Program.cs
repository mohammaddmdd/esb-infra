using Microsoft.Extensions.DependencyInjection;
using UnitTest.Interfaces;
using UnitTest.ORMProvider.Models;
using UnitTest.ORMProvider.DbTypes.Sql;
using UnitTest.ORMProvider.Dapper;
using UnitTest.ORMProvider;

namespace UnitTestGeneratorApp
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
            var services = new ServiceCollection();
            services.AddSingleton<SqlHandler>();
            services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
            services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
            services.AddSingleton<IDapperHandler, DapperHandler>();
            services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            services.AddScoped<Main>();
            using (ServiceProvider serviceProvider = services.BuildServiceProvider())
            {
                var form1 = serviceProvider.GetRequiredService<Main>();
                Application.Run(form1);
            }
        }
    }
}