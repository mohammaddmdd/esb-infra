using ProxyApi.Helper;
using ProxyApi.LogExtensions;
using ProxyApi.Models;
using ProxyApi.Workers;
using Serilog;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.ExternalRequestHandler.Bootstrappers;
using ServiceBus.ApiGateway.ExternalRequestHandler.HostedServices;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using Quartz.Impl;
using Quartz.Spi;
using Quartz;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using DotNet.Extensions.Configuration.Zookeeper;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.JobProvider;
using ProxyApi.Bootstraper;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;

namespace ProxyApi
{
    public class Program
	{
		private static IHttpContextAccessor _contextAccessor;
		private static DbConnectionOptions _dbConnectionOptions = new DbConnectionOptions();
		//private static JObject _appsettings;
		private static IConfiguration _configuration;

		public static void Main(string[] args)
		{
			ThreadPool.SetMaxThreads(999999, 999999);

			var builder = WebApplication.CreateBuilder(args);
			var environment = builder.Environment;
			var instance = args.GetInstanceName();

			//var nodeControlManager = new NodeControlManager();
			//string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
			//var infraAppSettingHandler = new InfraAppSettingHandler();
			//_appsettings = infraAppSettingHandler.GetInfraAppSettings(Constants.ProxyApi, appVersion, GetIpAddress(), environment.IsDevelopment());

			_configuration = new ConfigurationBuilder()
							  //.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
							  //.SetBasePath(Directory.GetCurrentDirectory())
							  .AddJsonFile("hostsettings.json", optional: true)
							  .AddAllZookeeper(NodeType.Proxy.ToString(), instance)
							  .AddEnvironmentVariables()
							  .AddCommandLine(args)
							  .Build();

			var serilogSettings = new ConfigurationBuilder()
							   .AddJsonFile("serilogsettings.json", optional: true)
							   .Build();

			_contextAccessor = new HttpContextAccessor();
			var configs = new LoggerConfiguration()
				.Destructure.AsScalar<byte[]>()
				.ReadFrom.Configuration(serilogSettings)
				//.Destructure.With(new SensitiveDataDestructuringPolicy(_logOptions))
				//.WriteTo.Console()
				.Enrich.WithThreadId()
				.Enrich.WithRequestId(_contextAccessor)
				.Enrich.FromLogContext()
				.CreateLogger();

			//        Log.Logger = new LoggerConfiguration()
			//.MinimumLevel.Override("Microsoft", LogEventLevel.Information)
			//.Enrich.FromLogContext()
			//.WriteTo.Async(writeTo => writeTo.Console()) // <<#<<#<<
			//.CreateLogger();


			Log.Logger = configs;
			try
			{
				ThreadPool.GetAvailableThreads(out var availableThCount, out var completionPortTh);
				Log.Information($@"wThread:{availableThCount} ioThread:{completionPortTh}.");
				//Log.Information("+++++++++++++++++++++++++++++++++++ Starting up ++++++++++++++++++++++++++++++++");
				CreateHostBuilder(args).Build().Run();
			}
			catch (Exception ex)
			{
				Log.Fatal(ex, "+++++++++++++++++++++++++++++++++++ Application start-up failed ++++++++++++++++++++++++++++++++");
			}
			finally
			{
				Log.CloseAndFlush();
			}
		}

		public static IHostBuilder CreateHostBuilder(string[] args)
		{
			var instance = args.GetInstanceName();

			return Host.CreateDefaultBuilder(args)
				.UseSerilog()
				.ConfigureLogging((context, logging) =>
				{
					logging.AddObservabilityLog(_configuration);
				})
				.ConfigureAppConfiguration(cfg =>
				{
					//cfg.Sources.Clear();
					cfg
					 //.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
					 .AddAllZookeeper(NodeType.Proxy.ToString(), instance)
					 .AddEnvironmentVariables();
				})
				.ConfigureWebHostDefaults(webBuilder =>
				{
					webBuilder.UseStartup<Startup>();
					webBuilder.UseConfiguration(_configuration);
				}).ConfigureServices((hostContext, services) =>
				{
					var sp = services.BuildServiceProvider();
					var loggerFactory = sp.GetService<ILoggerFactory>();
					services.SetupObservability(NodeType.Proxy.ToString(), _configuration, loggerFactory);

					services.AddSingleton<IHttpContextAccessor>(_contextAccessor);
					services.AddSingleton(_ => _configuration);

					services.AddHostedService<LifetimeEventsHostedService>();
					services.AddHostedService<GetAllQueuesHostedService>();
					//services.AddSingleton<IActiveMQInternalHandler, ActiveMQueueInternalHandler>();
					//services.AddSingleton<IActiveMQExternalHandler, ActiveMQueueExternalHandler>();
					//services.AddSingleton(_appsettings.SelectToken("JsonConvertConfigs").JsonDeserializeWithSafeTime<JsonConvertConfigs>());
					services.AddSingleton<IActiveMqHandler, ActiveMqHandler>();
					//services.AddSingleton<IMessageListener, ListenerContainer>();
					services.AddSingleton<IGeneralListenerContainer, GeneralListenerContainer>();
					services.AddSingleton<IInitiateActiveMq, ActiveMqInitializer>();
					services.AddSingleton<IClock, SystemClock>();
					services.AddSingleton<IAesCryptography, AesCryptography>();

					Bootstrapper.Wireup_ExtrnalRequestHandler(hostContext, services, _configuration);

					DecodeAndRegisterDbConnectionOptions(hostContext, services);

					#region ConnectionPool

					DbConnectionBootstrapper.Wireup_Oracle_LoadBalancedPools(_dbConnectionOptions, services);
					DbConnectionBootstrapper.Wireup_Sql_LoadBalancedPools(_dbConnectionOptions, services);
					DbConnectionBootstrapper.Wireup_MySql_LoadBalancedPools(_dbConnectionOptions, services);

					#endregion

					//services.AddSingleton<IJobFactory, SingletonKeyFactory>();
					//services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();

					services.AddNodeControlService(_configuration);

                    var logger = sp.GetService<ILogger<DnsToIpConvertor>>();
                    var _redisConfigurations = new RedisConfigurations();
					_redisConfigurations.Set(_configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>(), logger);
					services.AddSingleton(_redisConfigurations);
					InfraAndDashboardCacheBootstrapper.WireUp(services, _redisConfigurations);

					services.AddScoped<IBackendCacheService, BackendCacheService>();
					services.AddSingleton<InfraAppSettingHandler>();
					services.AddSingleton<IAppSettingHandler, InfraAppSettingsHandler>();

					services.AddJobManager<JobsBootstrapper>();
				});
		}

		private static void DecodeAndRegisterDbConnectionOptions(HostBuilderContext hostContext, IServiceCollection services)
		{
			_dbConnectionOptions.Set(_configuration.GetSection("DbConnections").Get<DbConnectionOptions>());
			var decodPasswordInConnectionsString = _configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
			if (!decodPasswordInConnectionsString)
			{
				services.AddSingleton(_dbConnectionOptions);
				return;
			}

			var sp = services.BuildServiceProvider();
			var aesCryptography = sp.GetService<IAesCryptography>();
			var logger = sp.GetService<ILogger<ConectionStringDecoderEncoderDecoder>>();
			var decoder = new ConectionStringDecoderEncoderDecoder(aesCryptography, logger);
			services.AddSingleton(decoder);
			var key = _configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
			_dbConnectionOptions.DecodeConnectionStrings(decoder, key);
			services.AddSingleton(_dbConnectionOptions);
		}
	}
}
