using Serilog;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTS.Config;
using ServiceBus.ApiGateway.BTS.GeneralModels;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.ApiGateway.ExternalRequestHandler.HostedServices;
using ServiceBus.ApiGateway.ExternalRequestHandler.Http;
using ServiceBus.ApiGateway.ExternalRequestHandler.DB;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ORMProvider.Models;
using ServiceBus.ORMProvider;
using ServiceBus.QueueProvider.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.BTS.Controller;
using ServiceBus.ApiGateway.BTS.ProcessByQueue;
using ServiceBus.ApiGateway.Core.Business.Enums;
using DotNet.Extensions.Configuration.Zookeeper;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.JobProvider;
using ServiceBus.ApiGateway.BTS.Bootstraper;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;

namespace ServiceBus.ApiGateway.BTS
{
    public class Program
	{
		//private static JObject _appsettings;
		private static IConfigurationRoot _configuration;
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);
			var environment = builder.Environment;
			var instance = args.GetInstanceName();

			//string _zone = string.Empty;
			//if (args.Any(s => s.Contains("ESB_Zone")))
			//	_zone = args.FirstOrDefault(s => s.Contains("ESB_Zone")).SplitString("=")[1];
			//else
			//	_zone = Environment.GetEnvironmentVariable("ESB_Zone");

			//var nodeControlManager = new NodeControlManager();
			//         string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
			//         var infraAppSettingHandler = new InfraAppSettingHandler();
			//         _appsettings = infraAppSettingHandler.GetInfraAppSettings(Constants.BTS, appVersion, GetIpAddress(), environment.IsDevelopment());

			_configuration = new ConfigurationBuilder()
			  //.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
			  //.SetBasePath(Directory.GetCurrentDirectory())
			  .AddJsonFile("hostsettings.json", optional: true)
			  .AddAllZookeeper(NodeType.Bts.ToString(), instance)
			  .AddEnvironmentVariables()
			  .AddCommandLine(args)
			  .Build();

			var serilogSettings = new ConfigurationBuilder()
				.AddJsonFile("serilogsettings.json", optional: true)
				.Build();
			var configs = new LoggerConfiguration()
				.Destructure.AsScalar<byte[]>()
				.ReadFrom.Configuration(serilogSettings)
				//.Destructure.With(new SensitiveDataDestructuringPolicy(_logOptions))
				.Enrich.WithThreadId()
				//.Enrich.WithRequestId(_contextAccessor)
				.Enrich.FromLogContext()
				.CreateLogger();

			StaticLogger.Logger = configs;
			Log.Logger = configs;

			//Debugging.Log = Log.Logger;
			try
			{
				//Log.Information("+++++++++++++++++++++++++++++++++++ Starting up ++++++++++++++++++++++++++++++++");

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
					.AddAllZookeeper(NodeType.Bts.ToString(), instance)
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

					services.SetupObservability(NodeType.Bts.ToString(), _configuration, loggerFactory);

					(var writeConnectionString, var readConnectionString, var archieveConnectionString, var oracleWriteConnectionString, var archiveSqlConnectionString) = GetConnectionStrings(hostContext, services, _configuration);

					Bootstrapper.SetConnectionString(writeConnectionString, readConnectionString, archieveConnectionString, oracleWriteConnectionString, archiveSqlConnectionString);
					services.AddMemoryCache();
					services.AddSingleton(_ => _configuration);

					ConfigurationOptions(services);

					Bootstrapper.Wireup(services, _configuration.GetValue<string>("DbType").ToUpper(), _configuration);

					services.AddJobManager<JobsBootstrapper>();

					#region Singleton

					services.AddSingleton<IActiveMqListenToQueue, ActiveMqListenToQueue>();

					var _queueOption = new QueueConfiguration();
					_queueOption.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
					services.AddSingleton(_queueOption);

					services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
					services.AddSingleton<IInitiateActiveMq, InitiateActiveMq>();
					services.AddSingleton<IQueueRequestHandler, QueueRequestHandler>();
					services.AddSingleton<ExternalRequestHandler.Interface.IActiveMqHandler, ExternalRequestHandler.Models.ActiveMqHandler>();
					services.AddSingleton<IActiveMQExternalHandler, ActiveMQueueExternalHandler>();
					services.AddSingleton<IActiveMqExternalCommon, ActiveMqExternalCommon>();
					services.AddSingleton<RRMConfiguration>();
					services.AddSingleton<JsonConvertConfigs>();

					//services.AddSingleton<IJobFactory, SingletonKeyFactory>();
					//services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();

					services.AddNodeControlService(_configuration);

					services.AddScoped<TransactionController>();
					services.AddScoped<ArdController>();
					services.AddScoped<AsyncInquiryController>();
					services.AddScoped<AsyncRequestController>();
					services.AddScoped<ReportController>();

					services.AddScoped<BtsMessageHandler>();
					services.AddSingleton<BtsQueueRequestProcessor>();
					services.AddSingleton<ControllerContainer>();

                    var logger = sp.GetService<ILogger<DnsToIpConvertor>>();
                    var _redisConfigurations = new RedisConfigurations();
					_redisConfigurations.Set(_configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>(), logger);
					services.AddSingleton(_redisConfigurations);
					InfraAndDashboardCacheBootstrapper.WireUp(services, _redisConfigurations);

					services.AddScoped<IBackendCacheService, BackendCacheService>();

					services.AddSingleton<InfraAppSettingHandler>();
					services.AddSingleton<IAppSettingHandler, InfraAppSettingsHandler>();

					#endregion

					GetAllQueuesHostedService.HardCodedQueueList.Add(ActiveMqQueueName.Btstransactions.ToString());
					GetAllQueuesHostedService.HardCodedQueueList.Add(ActiveMqQueueName.Btsreports.ToString());

					services.AddHostedService<GetAllQueuesHostedService>();
					services.AddSingleton<IGeneralListenerContainer, BTSGeneralListenerContainer>();

					services.AddSingleton<IHttpRequestHandler, HttpRequestHandler>();
					services.AddSingleton<IActiveMqHandler, ActiveMqHandler>();
					services.AddSingleton<IHttpClientServiceResolver, HttpClientServiceResolver>();
					services.AddSingleton<HttpClientFactoryWithoutCookie>();
					services.AddSingleton<HttpClientFactoryByThumbPrintWithoutCookie>();
					services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
					services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
					services.AddSingleton<EncoderDecoderHandler>();
					services.AddSingleton<IAesCryptography, AesCryptography>();
					services.AddSingleton<HttpClientFactoryByThumbPrint>();
					services.AddSingleton<IActiveMQExternalHandler, ActiveMQueueExternalHandler>();
					services.AddSingleton<IActiveMqExternalCommon, ActiveMqExternalCommon>();
					services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
					services.AddSingleton<IActiveMqListenToQueue, ActiveMqListenToQueue>();
					services.AddSingleton<IQueueRequestHandler, QueueRequestHandler>();
					services.AddSingleton<IDbRequestHandler, DbRequestHandler>();
					services.AddSingleton<HttpClientFactoryWithSocketsHttpHandlerSetting>();

					services.AddSingleton(_configuration.GetSection("RRMConfiguration").Get<RRMConfiguration>());
					services.AddSingleton(_configuration.GetSection("JsonConvertConfigs").Get<JsonConvertConfigs>());

					var incomingQueueFilter = _configuration.GetSection("IncomingQFilter").Get<IncomingQFilter>();
					if (incomingQueueFilter == null)
						services.AddSingleton<IncomingQFilter>();
					else
						services.AddSingleton(_configuration.GetSection("IncomingQFilter").Get<IncomingQFilter>());
				});
		}

		private static (string writeConnectionString, string readConnectionString, string archieveConnectionString, string oracleWriteConnection, string sqlArchiveConnectionString) GetConnectionStrings(HostBuilderContext hostContext, IServiceCollection services, IConfigurationRoot configuration)
		{
			var writeConnectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("WriteConnection");
			var readConnectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("ReadConnection");
			var archieveConnectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("ArchiveConnection");
			var oracleWriteConnectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("OracleWriteConnection");
			var sqlArchiveConnectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("ArchiveSqlConnection");

			var decodPasswordInConnectionsString = _configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
			if (!decodPasswordInConnectionsString)
				return (writeConnectionString, readConnectionString, archieveConnectionString, oracleWriteConnectionString, sqlArchiveConnectionString);

			var key = _configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
			var decoder = RegisterAndGetDecoder(services);

			var decodedWriteConnectionString = decoder.Decode(writeConnectionString, key);
			var decodedReadConnectionString = decoder.Decode(readConnectionString, key);
			var decodedArchieveConnectionString = decoder.Decode(archieveConnectionString, key);
			var decodedOracleWriteConnectionString = decoder.Decode(oracleWriteConnectionString, key);
			return (decodedWriteConnectionString, decodedReadConnectionString, decodedArchieveConnectionString, decodedOracleWriteConnectionString, sqlArchiveConnectionString);
		}

		private static ConectionStringDecoderEncoderDecoder RegisterAndGetDecoder(IServiceCollection services)
		{
			services.AddSingleton<IAesCryptography, AesCryptography>();
			var sp = services.BuildServiceProvider();
			var aesCryptography = sp.GetService<IAesCryptography>();
			var logger = sp.GetService<ILogger<ConectionStringDecoderEncoderDecoder>>();
			var decoder = new ConectionStringDecoderEncoderDecoder(aesCryptography, logger);
			services.AddSingleton(decoder);
			return decoder;
		}

		private static void ConfigurationOptions(IServiceCollection services)
		{
			var _options = new Options();
			_options.Cms.Set(_configuration.GetSection("Cms").Get<CmsConfiguration>());
			_options.Core.Set(_configuration.GetSection("Core").Get<CoreConfiguration>());
			_options.Simulator.Set(_configuration.GetSection("Simulator").Get<SimulatorConfiguration>());
			_options.Btm.Set(_configuration.GetSection("Btm").Get<BtmConfiguration>());
			_options.Esb.Set(_configuration.GetSection("Esb").Get<EsbConfiguration>());
			_options.QueueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
			_options.Job.Set(_configuration.GetSection("Job").Get<JobConfiguration>());
			_options.UseDbHost = _configuration.GetValue<bool>("UseDbHost");
			_options.DbType = _configuration.GetValue<string>("DbType");
			_options.DispatcherOptions.Set(_configuration.GetSection("DispatcherOptions").Get<DispatcherOptions>());
			_options.Queues.Set(_configuration.GetSection("Queues").Get<Queues>());
			services.AddSingleton(_options);

			var _domainOptions = new BTM.Domain.Options();
			_domainOptions.Ard.Set(_configuration.GetSection("Ard").Get<BTM.Domain.Ard>());
			_domainOptions.Btm.Set(_configuration.GetSection("Btm").Get<BTM.Domain.BtmConfiguration>());
			_domainOptions.SymmetricKey = _configuration.GetValue<string>("SymmetricKey");
			services.AddSingleton(_domainOptions);
		}
	}
}
