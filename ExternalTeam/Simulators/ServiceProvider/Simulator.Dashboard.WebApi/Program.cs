using Serilog;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Hosting;
using Simulator.Shared.Models.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Simulator.Dashboard.WebApi
{
    public class Program
    {
        private static IHttpContextAccessor _contextAccessor;

        public static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                            .AddJsonFile("serilogsettings.json")
                            .Build();

            _contextAccessor = new HttpContextAccessor();

            var configs = new LoggerConfiguration()
                 .ReadFrom.Configuration(configuration)
                 .Enrich.WithRequestId(_contextAccessor)
                 .Enrich.FromLogContext()
                 .CreateLogger();

            StaticLogger.Logger = configs;
            Log.Logger = configs;
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseSerilog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                }).ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton(hostContext.Configuration.GetSection("Postman").Get<PostmanOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("HarimPostman").Get<HarimPostmanOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("HarimTool").Get<HarimToolOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("SahandPostman").Get<SahandPostmanOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("SahandTool").Get<SahandToolOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("SiaghTool").Get<SiaghToolOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("DbConnections").Get<DbConnectionOptions>());
                    services.AddSingleton(hostContext.Configuration.GetSection("SwitchTool").Get<SwitchToolOptions>());
                });
    }
}