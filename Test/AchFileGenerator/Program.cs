using ServiceBus.ApiGateway.Core.Business.Mediator;
namespace AchFileGenerator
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

            Options options = new Options();

            if (File.Exists("..\\..\\..\\appsettings.json"))
                options = File.ReadAllText("..\\..\\..\\appsettings.json").JsonDeserialize<Options>();
            else
                options = File.ReadAllText("appsettings.json").JsonDeserialize<Options>();


            //options.NormalIbans = options.NormalIbans[0].Split('\n');
            Settings.Options = options;
            Application.Run(new Form1());
        }
    }
}