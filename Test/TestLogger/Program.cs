using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestLogger
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                })
            .ConfigureLogging(cfg =>
            {
                cfg.ClearProviders();
                cfg.AddSerilog(CreateLogger());
            });


        private static Logger CreateLogger()
        {
            var serilogSettings = new ConfigurationBuilder()
                .AddJsonFile("serilogsettings.json", optional: true)
                .Build();
            var configs = new LoggerConfiguration()
                //.Destructure.AsScalar<byte[]>()
                .ReadFrom.Configuration(serilogSettings)
                .Enrich.WithThreadId()
                .Enrich.FromLogContext()
                //.Enrich.WithClientId(_httpContextAccessor)
                //.Enrich.WithRequestId()
                //.Enrich.WithRemoveExtraProperty()
                .CreateLogger();
            return configs;
        }
    }
}
