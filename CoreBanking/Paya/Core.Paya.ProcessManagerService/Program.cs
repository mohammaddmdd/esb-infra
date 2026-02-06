
using Quartz;
using Serilog;
using Quartz.Spi;
using Quartz.Impl;
using Serilog.Core;
using System.Diagnostics;
using ServiceBus.QueueProvider;
using Core.Paya.DataContext.EF;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Infra.Log;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.QueueProvider.Interfaces;
using Core.Paya.ProcessManagerService.Handler;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Business.Quartzes;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Jobs;
using ServiceBus.ApiGateway.Business.Throttle.Scheduler;
using ServiceBus.ApiGateway.Infra.HealthChecks.Middlewares;
using ConfigurationBuilder = Microsoft.Extensions.Configuration.ConfigurationBuilder;
using Core.Paya.Shared.ConfigModels;

namespace Core.Paya.ProcessManagerService
{
    public class Program
    {
        private static IConfigurationRoot _configuration;
        private static RedisConfigurations _redisConfigurations;
        private static HealthCheckOptions _healthCheckOptions;
        private static LogOptions _logOptions;
        private static DbConnectionOptions _dbConnectionOptions;
        private readonly QueueConfiguration _options;
        private IQueueRequestHandler _queueRequestHandler;

        static StreamWriter selfLogSW = null;

        public static void Main(string[] args)
        {
            var settings = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json", false, false)
               .Build();
            var internalLoggerFileDir = settings.GetSection("InternalLoggerFileDir").Value;
            internalLoggerFileDir = string.IsNullOrWhiteSpace(internalLoggerFileDir) ?
               AppDomain.CurrentDomain.BaseDirectory : internalLoggerFileDir.EndsWith("\\") ?
                   internalLoggerFileDir : internalLoggerFileDir + "\\";

            internalLoggerFileDir += "InternalLoggerFile" + Guid.NewGuid() + ".txt";

            selfLogSW = !File.Exists(internalLoggerFileDir)
                ? File.CreateText(internalLoggerFileDir)
                : new StreamWriter(internalLoggerFileDir, true);
            Serilog.Debugging.SelfLog.Enable(TextWriter.Synchronized(selfLogSW));


            try
            {
                CreateDefaultHost(args);

            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "-------------Unable to Create HOST -------------------------");
                Log.Fatal(ex, ex.Message);
                Console.WriteLine(ex);

            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void CreateDefaultHost(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
            Console.WriteLine("Host Created successfuly");
        }
        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("hostsettings.json", optional: true, reloadOnChange: false)
                .AddCommandLine(args)
                .Build();

            return Host.CreateDefaultBuilder(args)

                .ConfigureLogging((context, logging) =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                    logging.AddDebug();
                    logging.AddConfiguration(context.Configuration.GetSection("Logging"));
                    logging.AddSerilog(CreateLogger());
                })

                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseConfiguration(config);
                    webBuilder.UseStartup<Startup>();

                }).ConfigureServices((hostContext, services) =>
               {
                   CreateDependencyContainer(hostContext, services);
               });

        }

        private static void CreateDependencyContainer(HostBuilderContext hostContext, IServiceCollection services)
        {
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, false).Build();
            _redisConfigurations = _configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>();

            _logOptions = new LogOptions();
            services.AddSingleton<ILoggerFactory, LoggerFactory>();
            services.AddSingleton(_ => _configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
            services.AddSingleton(_ => _configuration.GetSection("ESBConfig").Get<ESBConfig>());
            services.AddSingleton(_ => _configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>());

            services.AddSingleton<ILoggerFactory, LoggerFactory>();

            (var decoder, var connectionString) = RegisterAndGetConnectionString(services);

            services.AddScoped<CorePayaContext>();
           
            var healthCheckBuilder = services.AddHealthChecks();
            if (_redisConfigurations.UseCache)
            {
                var redisConnectioString =
                    $@"{_redisConfigurations.Hosts}" +
                    $@",ConnectTimeout={_redisConfigurations.ConnectTimeout}" +
                    $@",password={_redisConfigurations.Password}" +
                    $@",defaultDatabase={_redisConfigurations.Database}";
                //healthCheckBuilder.AddRedis(redisConnectioString);
            }

            InfraAndDashboardCacheBootstrapper.WireUp(services, _redisConfigurations);

            services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
            services.AddSingleton<IInitiateActiveMq, InitiateActiveMq>();

            services.AddSingleton<IJobFactory, SingletonKeyFactory>();
            services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();
            services.AddSingleton<ReferenceNumberGeneratorJob>();

            services.AddSingleton<NodeControlManager>();
            services.AddSingleton(_ => hostContext.Configuration.GetSection("NodeControlUnit").Get<NodeControlUnitConfiguration>());
            services.AddHostedService<AnalyticsRecorderHostedService>();
            services.AddSingleton<AnalyticsRecorderJob>();

            services.AddMemoryCache();

            services.AddSingleton(serviceProvider =>
            {

                var webHostEnvironment = serviceProvider.GetService<IWebHostEnvironment>();
                var nProcessID = Process.GetCurrentProcess().Id.ToString();
                var nodeId = Environment.MachineName + "/" + webHostEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;

                return new CurrentNodeIdProvider(nodeId);
            });

        }

        private static (ConectionStringDecoderEncoderDecoder, string) RegisterAndGetConnectionString(IServiceCollection services)
        {
            _dbConnectionOptions = _configuration.GetSection("ConnectionStrings").Get<DbConnectionOptions>();
            var connectionString = _configuration.GetConnectionString("OracleConnectionString");
            var decodPasswordInConnectionsString = _configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
            if (!decodPasswordInConnectionsString)
            {
                services.AddSingleton(_dbConnectionOptions);
                return (null, connectionString);
            }
            var sp = services.BuildServiceProvider();
            var aesCryptography = sp.GetService<IAesCryptography>();
            var logger = sp.GetService<ILogger<ConectionStringDecoderEncoderDecoder>>();
            var decoder = new ConectionStringDecoderEncoderDecoder(aesCryptography, logger);
            services.AddSingleton(decoder);
            var key = _configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
            var decodedConnectionString = decoder.Decode(connectionString, key);

            _dbConnectionOptions.DecodeConnectionStrings(decoder, key);
            services.AddSingleton(_dbConnectionOptions);

            return (decoder, decodedConnectionString);

        }

        private static Logger CreateLogger()
        {
            var serilogSettings = new ConfigurationBuilder()
                .AddJsonFile("serilogsettings.json", optional: true)
                .Build();
            var configs = new LoggerConfiguration()
                .Destructure.AsScalar<byte[]>()
                .ReadFrom.Configuration(serilogSettings)
                .Enrich.WithThreadId()
                .Enrich.FromLogContext()
                //.Enrich.WithClientId(_httpContextAccessor)
                .Enrich.WithRequestId()
                .Enrich.WithRemoveExtraProperty()
                .CreateLogger();
            StaticLogger.Logger = configs;
            Log.Logger = configs;
            return configs;
        }
    }
}
