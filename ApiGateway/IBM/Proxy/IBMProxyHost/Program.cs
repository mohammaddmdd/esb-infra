using Serilog;
using ServiceBus.ApiGateway.Core.Business.Options;
using Quartz.Impl;
using Quartz.Spi;
using Quartz;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Business.Throttle.Scheduler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using DotNet.Extensions.Configuration.Zookeeper;
using ServiceBus.QueueProvider.Contract.IBM;
using ServiceBus.QueueProvider.IBM.HandlerFactory;
using ServiceBus.QueueProvider.IBM.Queue.Producer.DynamicProducer;
using ConfigurationBuilder = Microsoft.Extensions.Configuration.ConfigurationBuilder;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider;
using IBMProxy.Queues.HelperHandlers;
using IBMProxy.Jobs.ESB;
using IBMProxy.JobBases.SingleThreadProcessors;
using IBMProxy.JobBases.LogicProcessors;
using IBMProxy.JobBases.Timer;
using IBMProxy.Configs;
using IBMProxy.Jobs.Core;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ORMProvider.DbTypes.Sql;
using ServiceBus.ORMProvider.DbTypes.MySql;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ORMProvider.DbTypes.Oracle;
using ServiceBus.ORMProvider.Models;
using ServiceBus.ORMProvider;
using ServiceBus.ORMProvider.Dapper;
using ServiceBus.ORMProvider.Dapper.Interfaces;

namespace IBMProxyHost
{
	public class Program
	{
		private static IHttpContextAccessor _contextAccessor;
		private static IConfiguration _configuration;
		private static DbConnectionOptions _dbConnectionOptions = new DbConnectionOptions();
	
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);
			var environment = builder.Environment;
            var instance = args.GetInstanceName();

            _configuration = new ConfigurationBuilder()
							  .AddJsonFile("hostsettings.json", optional: true)
							  .AddAllZookeeper(NodeType.IBMProxy.ToString(), instance)
							  .AddCommandLine(args)
							  .Build();

			var serilogSettings = new ConfigurationBuilder()
							   .AddJsonFile("serilogsettings.json", optional: true)
							   .Build();

			_contextAccessor = new HttpContextAccessor();
			var configs = new LoggerConfiguration()
				.Destructure.AsScalar<byte[]>()
				.ReadFrom.Configuration(serilogSettings)
				.WriteTo.Console()
				.Enrich.WithThreadId()
				.Enrich.WithRequestId(_contextAccessor)
				.Enrich.FromLogContext()
				.CreateLogger();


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
				.ConfigureAppConfiguration(cfg =>
				{
					cfg
					 .AddAllZookeeper(NodeType.IBMProxy.ToString(), instance);
				})
				.ConfigureWebHostDefaults(webBuilder =>
				{
					webBuilder.UseStartup<Startup>();
					webBuilder.UseConfiguration(_configuration);
				}).ConfigureServices((hostContext, services) =>
				{
					services.AddSingleton<IHttpContextAccessor>(_contextAccessor);
					services.AddSingleton(_ => _configuration);

					services.AddSingleton<IIBMMessagingSterategyFactory, IBMMessagingSterategyFactory>();
					services.AddSingleton<IBMDynamicProducerHandler>();

                    services.AddNodeControlService(_configuration);
					

					//services.AddHostedService<AnalyticsRecorderHostedService>();
					//services.AddSingleton<AnalyticsRecorderJob>();
					
					//services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();
					//services.AddSingleton<IJobFactory, SingletonKeyFactory>();

					var _redisConfigurations = new RedisConfigurations();
					_redisConfigurations.Set(_configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>());
					services.AddSingleton(_redisConfigurations);
					InfraAndDashboardCacheBootstrapper.WireUp(services, _redisConfigurations);

					services.AddScoped<IBackendCacheService, BackendCacheService>();

					services.AddSingleton<IIBMMessagingSterategyFactory, IBMMessagingSterategyFactory>();
					services.AddSingleton<IBMDynamicProducerHandler>();
					services.AddSingleton<IProxyQueueHandlerFactory, ProxyQueueHandlerFactory>();
					services.AddSingleton<IHandlerFinder, HandlerContainer>();

					services.AddSingleton<InfraAppSettingHandler>();
					services.AddSingleton<IAppSettingHandler, NullObjectInfraAppSettingsHandler>();

					services.AddSingleton<IInitiateActiveMq, ActiveMqInitializer>();
					services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();

					services.AddScoped(typeof(IServiceLogicProcessor<ESBJobOptions>), typeof(ESBLogicProcessor));
					services.AddSingleton(typeof(ISingleThreadProcessor<ESBJobOptions>), typeof(ESBSingleThreadLogicProcessor));
					services.AddSingleton(typeof(ITimerRunner<ESBJobOptions>), typeof(ESBTimerRunner));
					
					services.AddScoped(typeof(IServiceLogicProcessor<CoreJobOptions>), typeof(CoreLogicProcessor));
					services.AddSingleton(typeof(ISingleThreadProcessor<CoreJobOptions>), typeof(CoreSingleThreadLogicProcessor));
					services.AddSingleton(typeof(ITimerRunner<CoreJobOptions>), typeof(CoreTimerRunner));

					var _queueConfiguration = new QueueConfiguration();
					_queueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
					services.AddSingleton(_queueConfiguration);


					services.AddScoped<ICryptographyService, CryptographyService>();
					services.AddScoped<IRsaCryptography, RsaCryptography>();
					services.AddScoped<ITripleDesCryptography, TripleDesCryptography>();
					services.AddScoped<ISwitchTripleDesCryptography, SwitchTripleDesCryptography>();
					services.AddSingleton<IAesCryptography, AesCryptography>();
					services.AddSingleton<SqlHandler>();
					services.AddSingleton<MySqlHandler>();
					services.AddSingleton<OracleHandler>();
					services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
					services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
					services.AddSingleton<IDapperHandler, DapperHandler>();
					services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
					services.AddSingleton<EncoderDecoderHandler>();
					services.AddMemoryCache();

					services.AddControllers();
					services.AddEndpointsApiExplorer();
					services.AddSwaggerGen();

					_dbConnectionOptions.Set(_configuration.GetSection("DbConnections").Get<DbConnectionOptions>());
					services.AddSingleton(_dbConnectionOptions);

					var csvCodes = _configuration.GetSection("ESBAcceptedCodes:codes").Get<string>();
					var codes = new ESBAcceptedCodes(csvCodes);
					services.AddSingleton(codes);

					//jobs
					var esbJobOptions = _configuration.GetSection("ESBJobOptions").Get<ESBJobOptions>();
					services.AddSingleton(esbJobOptions);
					if (esbJobOptions.JobEnabled)
						services.AddSingleton<ESBManagerJob>();

					var coreJobOptions = _configuration.GetSection("CoreJobOptions").Get<CoreJobOptions>();
					services.AddSingleton(coreJobOptions);
					if (coreJobOptions.JobEnabled)
						services.AddSingleton<CoreManagerJob>();
				});
		}

		
	}
}
