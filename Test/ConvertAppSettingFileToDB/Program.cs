using Microsoft.Extensions.Configuration;

namespace ConvertAppSettingFileToDB
{
    internal static class Program
    {
        public static IConfiguration Configuration;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var builder = new ConfigurationBuilder()
           .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
           .AddJsonFile("appsettings.json");
            Configuration = builder.Build();

            ApplicationConfiguration.Initialize();
            Application.Run(new ConvertJsonFileToDb());
        }
    }
}