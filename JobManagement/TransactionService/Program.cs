using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TransactionService.Data;
using Serilog;
using Serilog.Formatting.Compact;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Abstractions;
using StackExchange.Redis.Extensions.Core.Implementations;
using TransactionService.Jobs;

namespace TransactionService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
           .Enrich.FromLogContext()           
           .WriteTo.Console(new RenderedCompactJsonFormatter())           
           .CreateLogger();

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
            .UseSerilog()
            .ConfigureAppConfiguration((context, config) =>
            {
                var builder = new ConfigurationBuilder().
                SetBasePath(Directory.GetCurrentDirectory()).
                AddJsonFile("appsettings.json", false, true).
                //AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", false, true).
                AddEnvironmentVariables().
                Build();
            }).ConfigureServices((hostContext, services) =>
                {
                    var redisConfiguration = hostContext.Configuration.GetSection("Redis").Get<RedisConfiguration>();
                    services.AddSingleton(redisConfiguration);
                    services.AddSingleton<IRedisCacheClient, RedisCacheClient>();
                    services.AddSingleton<IRedisCacheConnectionPoolManager, RedisCacheConnectionPoolManager>();
                    services.AddSingleton<IRedisDefaultCacheClient, RedisDefaultCacheClient>();
                    services.AddSingleton<StackExchange.Redis.Extensions.Core.ISerializer, StackExchange.Redis.Extensions.MsgPack.MsgPackObjectSerializer>();


                    services.AddHostedService<Worker>();
                    services.AddHostedService<ReverseJobManagement>();
                    services.Configure<QueueConfiguration>(hostContext.Configuration.GetSection("QueueConfiguration"));

                });
    }
}
