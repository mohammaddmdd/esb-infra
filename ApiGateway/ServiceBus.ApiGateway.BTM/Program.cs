using System;
using System.IO;
using System.Threading;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.Controller;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Models;
using StackExchange.Redis.Extensions.Core.Abstractions;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.MsgPack;
using ServiceBus.ApiGateway.BTM.GeneralModels;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Services;
using ServiceBus.ApiGateway.BTM.GeneralModels.DI;
using ServiceBus.ApiGateway.BTM.InterFace;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var serilogSettings = new ConfigurationBuilder()
                .AddJsonFile("serilogsettings.json", optional: true)
                .Build();

            var configs = new LoggerConfiguration()
                .Destructure.AsScalar<byte[]>()
                .ReadFrom.Configuration(serilogSettings)
                .Enrich.WithThreadId()
                .Enrich.FromLogContext()
                .CreateLogger();
            Log.Logger = configs;
            //Debugging.Log = Log.Logger;
            try
            {
                //Log.Information("+++++++++++++++++++++++++++++++++++ Starting up ++++++++++++++++++++++++++++++++");
                Initialize();
                CreateHostBuilder(args).Build().Run();

            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "++++++++++++++++++++++++++++++++++++++++ Application start-up failed +++++++++++++++++++++++++++++++++++++");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("hostsettings.json", optional: true)
                .AddCommandLine(args)
                .Build();

            return Host.CreateDefaultBuilder(args)
                .UseSerilog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    webBuilder.UseConfiguration(config);
                }).ConfigureServices((hostContext, services) =>
                {
                    services.AddMemoryCache();

                    #region Scoped

                    services.AddScoped<TransactionsContext>();
                    services.AddScoped<TransactionController>();

                    #endregion

                    #region Singleton

                    services.AddSingleton<IGeneralReverseManager, GeneralReverseManager>();
                    services.AddSingleton<IRequestManager, RequestManager>();
                    services.AddSingleton<IReverseHandler, ReverseHandler>();
                    services.AddSingleton(hostContext.Configuration.GetSection("Redis").Get<RedisConfiguration>());
                    services.AddSingleton<IRedisCacheClient, RedisCacheClient>();
                    services.AddSingleton<IRedisCacheConnectionPoolManager, RedisCacheConnectionPoolManager>();
                    services.AddSingleton<INotifManager, NotifManager>();
                    services.AddSingleton<ISerializer, MsgPackObjectSerializer>();
                    services.AddSingleton<IActiveMqListenToQueue, ActiveMqListenToQueue>();
                    services.AddSingleton<TransactionListener>();
                    services.AddSingleton<TransactionExListener>();
                    services.AddSingleton(hostContext.Configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
                    services.AddSingleton<InterFace.IHttpClientFactory, HttpClientFactory>();
                    services.AddSingleton<IActiveMqInternalCommon, ActiveMqInternalCommon>();
                    services.AddSingleton<IActiveMQInternalHandler, ActiveMQueueInternalHandler>();
                    services.AddSingleton<IActiveMqHandler, ActiveMqHandler>();
                    services.AddSingleton<IActiveMqListenerServiceResolver, ActiveMqListenerServiceResolver>();
                    services.AddSingleton<IProcessReverseResponse, ProcessReverseResponse>();

                    #endregion

                    #region Jobs

                    var jobConfig = hostContext.Configuration.GetSection("Job").Get<JobConfiguration>();

                    if (jobConfig.TransactionInfo.Enabled)
                        services.AddHostedService<TransactionManagerService>();
                    if (jobConfig.TransactionExceptionInfo.Enabled)
                        services.AddHostedService<TransactionExceptionManagerService>();
                    if (jobConfig.ReverseJobInfo.Enabled)
                        services.AddHostedService<ReverseJobInfoService>();
                    if (jobConfig.Ard.Enabled)
                        services.AddHostedService<ArdManagerService>();
                    if (jobConfig.Notification.Enabled)
                        services.AddHostedService<NotificationService>();

                    #endregion

                });
        }

        public static void Initialize()
        {
            SemaphorSlimHelper.Trigger = new SemaphoreSlim(1, 1);
        }
    }
}
