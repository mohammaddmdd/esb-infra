using AutoMapper;
using DotNet.Extensions.Configuration.Zookeeper;
using infrastructures.configprovider;
using JsonFlatten;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;
using Serilog.Core;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Business.Headers;
using ServiceBus.ApiGateway.Business.Helper;
using ServiceBus.ApiGateway.Business.Mediator;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Authentication;
using ServiceBus.ApiGateway.Core.Business.Authentication.Implementation;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Core.Business.Headers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Concretes;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.Utility;
using ServiceBus.ApiGateway.Core.Infra.Utility.Concretes;
using ServiceBus.ApiGateway.ExternalRequestHandler.Bootstrappers;
using ServiceBus.ApiGateway.ExternalRequestHandler.HostedServices;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Infra.ApiRequest;
using ServiceBus.ApiGateway.Infra.Authorize.Basic;
using ServiceBus.ApiGateway.Infra.Authorize.OAuth;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Internal;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Output;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.OutPutFilter;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Service;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.Cache.MultipleConnection;
using ServiceBus.ApiGateway.Infra.Config;
using ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.Handlers;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using ServiceBus.ApiGateway.Infra.HealthChecks.Middlewares;
using ServiceBus.ApiGateway.Infra.HealthChecks.SocketCount;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.Infra.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.ObjectStorage;
using ServiceBus.ApiGateway.Infra.Workers;
using ServiceBus.ApiGateway.NewWebApi.Bootstraper;
using ServiceBus.ApiGateway.NewWebApi.Handler;
using ServiceBus.ApiGateway.NewWebApi.Handler.EventBus;
using ServiceBus.ApiGateway.NewWebApi.Handler.ExceptionHandler;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.ApiGateway.NewWebApi.HostedServices;
using ServiceBus.ApiGateway.NewWebApi.Jobs;
using ServiceBus.ApiGateway.NewWebApi.WireUps;
using ServiceBus.JobProvider;
using Spring.Messaging.Nms.Core;
using System.Data;
using System.Diagnostics;
using ConfigurationBuilder = Microsoft.Extensions.Configuration.ConfigurationBuilder;
using HttpClientFactory = ServiceBus.ApiGateway.Business.HttpClientFactory;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;

namespace ServiceBus.ApiGateway.NewWebApi
{
	public class Program
	{
		private static IConfigurationRoot _configuration;
		private static RedisConfigurations _redisConfigurations = new RedisConfigurations();
		private static HealthCheckOptions _healthCheckOptions;
		private static LogOptions _logOptions;
		private static RedisCacheConfigurations _redisCacheConfigurations = new RedisCacheConfigurations();
		private static DbConnectionOptions _dbConnectionOptions = new DbConnectionOptions();
		//private static JObject _appsettings;
		static StreamWriter selfLogSW = null;

		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);
			var environment = builder.Environment;
			var instance = args.GetInstanceName();

			//string _zone = string.Empty;
			//if (args.Any(s => s.Contains("ESB_Zone")))
			//    _zone = args.FirstOrDefault(s => s.Contains("ESB_Zone")).SplitString("=")[1];
			//else
			//    _zone = Environment.GetEnvironmentVariable("ESB_Zone");

			//string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
			//var nodeControlManager = new NodeControlManager();
			//var infraAppSettingHandler = new InfraAppSettingHandler();
			//_appsettings = infraAppSettingHandler.GetInfraAppSettings(Constants.ESB, appVersion, GetIpAddress(), environment.IsDevelopment());

			_configuration = new ConfigurationBuilder()
			   //.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
			   //.SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
			   .AddJsonFile("hostsettings.json", optional: true, reloadOnChange: false)
			   .AddAllZookeeper(NodeType.Esb.ToString(), instance)
			   .AddEnvironmentVariables()
			   .AddCommandLine(args)
			   .Build();

			var internalLoggerFileDir = _configuration.GetSection("InternalLoggerFileDir").Value;
			internalLoggerFileDir = string.IsNullOrWhiteSpace(internalLoggerFileDir) ?
			   AppDomain.CurrentDomain.BaseDirectory : (internalLoggerFileDir.EndsWith("\\") ?
				   internalLoggerFileDir : internalLoggerFileDir + "\\");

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
			var instance = args.GetInstanceName();
			//var config = new ConfigurationBuilder()
			//    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
			//    .AddJsonFile("hostsettings.json", optional: true, reloadOnChange: false)
			//    .AddCommandLine(args)
			//    .Build();

			return Host.CreateDefaultBuilder(args)

				.ConfigureLogging((context, logging) =>
				{
					logging.ClearProviders();
					if (!OperatingSystem.IsLinux())
					{
						logging.AddConsole();
						logging.AddDebug();
					}
					logging.AddConfiguration(_configuration.GetSection("Logging"));
					logging.AddSerilog(CreateLogger());
					logging.AddObservabilityLog(_configuration);
				})
				.ConfigureAppConfiguration(cfg =>
				{
					//cfg.Sources.Clear();
					cfg
					//.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
					.AddAllZookeeper(NodeType.Esb.ToString(), instance)
					.AddEnvironmentVariables();

				})
				.ConfigureWebHostDefaults(webBuilder =>
				{
					webBuilder.UseConfiguration(_configuration);
					webBuilder.UseStartup<Startup>();

				}).ConfigureServices((hostContext, services) =>
			   {
				   var sp = services.BuildServiceProvider();
				   var loggerFactory = sp.GetService<ILoggerFactory>();

				   services.SetupObservability(NodeType.Esb.ToString(), _configuration, loggerFactory);

				   CreateDependencyContainer(hostContext, services);
			   });

		}

		private static void CreateDependencyContainer(HostBuilderContext hostContext, IServiceCollection services)
		{
			var _queueRequestOption = new QueueRequestOption();
			var _dispatcherOptions = new DispatcherOptions();

			var sp = services.BuildServiceProvider();
			var logger = sp.GetService<ILogger<DnsToIpConvertor>>();

			_redisConfigurations.Set(_configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>(), logger);
			_redisCacheConfigurations.Set(_configuration.GetSection("RedisCacheConfigurations").Get<RedisCacheConfigurations>(), logger);
			_healthCheckOptions = _configuration.GetSection("HealthCheckOptions").Get<HealthCheckOptions>();
			_queueRequestOption.Set(_configuration.GetSection("QueueRequestOptions").Get<QueueRequestOption>());
			_dispatcherOptions.Set(_configuration.GetSection("DispatcherOptions").Get<DispatcherOptions>());

			_logOptions = new LogOptions();
			services.AddSingleton<ILoggerFactory, LoggerFactory>();
			services.AddSingleton(_ => _queueRequestOption);
			services.AddSingleton(_ => _redisCacheConfigurations);
			services.AddSingleton(_ => _redisConfigurations);

			services.AddScoped(_ => _logOptions);
			services.AddSingleton(_ => _configuration.GetSection("CloudOptions").Get<CloudOptions>());
			services.AddSingleton(_ => _dispatcherOptions);

			services.AddSingleton<ApiInputTypeDictionary>();
			services.AddHttpContextAccessor();
			services.AddSingleton<TransactionStorageTemporaryManager>();
			services.AddScoped<TransactionStorageTemporaryRunner>();

			#region cryptography
			services.AddScoped<ICryptographyService, CryptographyService>();
			services.AddScoped<IRsaCryptography, RsaCryptography>();
			services.AddScoped<ITripleDesCryptography, TripleDesCryptography>();
			services.AddScoped<ISwitchTripleDesCryptography, SwitchTripleDesCryptography>();
			services.AddSingleton<IAesCryptography, AesCryptography>();

			// Harim Injection 
			services.AddScoped<IHarimCryptographyService, HarimCryptographyService>();
			services.AddScoped<IHarimAesCryptography, HarimAesCryptography>();
			services.AddScoped<IHarimRsaCryptography, HarimRsaCryptography>();
			#endregion

			(var decoder, var connectionString) = RegisterAndGetConnectionString(services);

			var healthCheckBuilder = services.AddHealthChecks();
			//healthCheckBuilder.AddSqlServer(connectionString);
			if (_redisConfigurations.UseCache)
			{
				var redisConnectioString =
					$@"{_redisConfigurations.Hosts}" +
					$@",ConnectTimeout={_redisConfigurations.ConnectTimeout}" +
					$@",password={_redisConfigurations.Password}" +
					$@",defaultDatabase={_redisConfigurations.Database}";
				//healthCheckBuilder.AddRedis(redisConnectioString);

			}
			healthCheckBuilder.AddSocketCountHealthCheck(
				new SocketCountHealthCheckOptions(_healthCheckOptions.SocketCount));
			services.AddControllers();
			services.Configure<IISServerOptions>(options =>
			{
				options.AllowSynchronousIO = true;
				options.MaxRequestBodySize = int.MaxValue;
			});
			services.Configure<KestrelServerOptions>(options =>
			{
				options.AllowSynchronousIO = true;
				options.Limits.MaxRequestBodySize = null;
			});

			var mapperConfig = new MapperConfiguration(mc =>
			{
				mc.AddProfile(new MapperProfile());
			});
			IMapper mapper = mapperConfig.CreateMapper();
			services.AddSingleton(mapper);

			services.AddScoped<RequestContext>();
			services.AddScoped<RequestConnectionInfo>();
			services.AddSingleton<EsbRequestDelegate>(_ =>
			{
				return (requestContext) => Task.CompletedTask;
			});

			services.AddSingleton<IAppBuilder, AppBuilder>();
			services.AddSingleton<SelfCallAppBuilder>();
			services.AddSingleton<GroupPipelineAppBuilder>();
			services.AddScoped<IHeaderDictionary, HeaderDictionary>();
			services.AddSingleton<ICurrentUser, CurrentUser>();
			services.TryAddSingleton(typeof(IOptions<>), typeof(Options<>));

			services.AddSingleton<ISignatureUtil, SignatureUtil>();
			services.AddScoped<IClientIpUtil, ClientIpUtil>();
			services.AddSingleton(_ => _configuration);

			CustomConfigurationRoot config = _configuration.CreateCustomConfig(decoder);
			services.AddSingleton(_ => config);
			services.AddScoped(_ => BaseContext.CreateContext(new Infra.CurrentUser(), config, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/));

			services.AddScoped<IThrottleRepository, CacheRepository>();
			services.AddScoped<IThrottleHandler, ThrottleHandler>();
			services.AddScoped<ISubscriptionThrottleService, SubscriptionThrottleService>();
			services.AddScoped<IIncrementThrottleHandler, IncrementThrottleHandler>();
			services.AddScoped<IRedirectRequestHelperFactory, RedirectRequestHelperFactory>();
			services.AddScoped<IRequestManager, RequestManager>();
			services.AddScoped<IMediatorHandler, ClassMediatorHandler>();
			services.AddScoped<IHttpClientFactory, HttpClientFactory>();

			services.AddScoped<IDispatcher, Dispatcher>();
			var flagOptions = new FlagOptions();
			flagOptions.Set(_configuration.GetSection("FlagOptions").Get<FlagOptions>());
			if (!string.IsNullOrEmpty(flagOptions.PrivateKeyPath))
			{
				flagOptions.XmlPrivateKey = File.ReadAllText(flagOptions.PrivateKeyPath);
			}

			services.AddSingleton(flagOptions);
			services.AddScoped<IClientKeyStore, ClientKeyStore>();
			services.AddScoped<IRequestHandlerSync, RequestHandlerSync>();
			services.AddScoped<IRequestHandlerAsync, RequestHandlerAsync>();
			services.AddScoped<IRequestHandlerAsyncInquiry, RequestHandlerAsyncInquiry>();
			services.AddScoped<IRequestResponseSettingHandler, RequestResponseSettingHandler>();
			services.AddScoped<IRequestCacheHandler, RequestCacheHandler>();

			services.AddScoped<ILimitationHandler, LimitationHandler>();
			services.AddScoped<IBasicAuthorize, BasicAuthorize>();
			services.AddScoped<IOAuthAuthorize, OAuthAuthorize>();
			services.AddScoped<IHeadersHandler, Handler.HeadersHandler>();
			services.AddScoped<IAuthorizeHandler, AuthorizeHandler>();
			services.AddScoped<ISystemHeaderResolverFactory, SystemHeaderResolverFactory>();
			services.AddScoped<ISystemHeaderResolver, ApiKeySystemHeaderResolver>();
			services.AddScoped<ISystemHeaderResolver, ClientIpSystemHeaderResolver>();
			services.AddScoped<ISystemHeaderResolver, RequestIdSystemHeaderResolver>();
			services.AddScoped<ISystemHeaderResolver, FlagSystemHeaderResolver>();

			services.AddScoped<IBusinessRuleEngineHandler, BusinessRuleEngineHandler>();

			services.AddSingleton<IBusinessRuleEngineInternal, BusinessRuleEngineInternal>();
			services.AddSingleton<IBusinessRuleEngineService, BusinessRuleEngineService>();
			services.AddSingleton<IBusinessRuleEngineOutput, BusinessRuleEngineOutput>();
			services.AddSingleton<IBusinessRuleEngineOutPutFilter, BusinessRuleEngineOutPutFilter>();
			services.AddSingleton<IInitiateActiveMq, InitiateActiveMq>();
			services.AddSingleton<IMessageListener, EsbAsyncRequestListener>();
			services.AddSingleton<IActiveMqHandlerContainer, ActiveMqHandlerContainer>();
			services.AddSingleton<IRequestWorker, EsbAsyncRequestWorker>();
			services.AddSingleton<SelfCallEsbHandler>();
			services.AddSingleton<GroupPipelineHandler>();
			services.AddSingleton<DlqConsumer>();

			services.AddJobManager<JobsBootstrapper>();
			services.AddSingleton<ReferenceNumberGeneratorJob>();
			services.AddSingleton<RemoveExpireKeysJob>();

			Bootstrapper.Wireup_ExtrnalRequestHandler(hostContext, services, _configuration);

			#region ConditionalRegistration

			services.AddScoped<IExceptionHandlerVer2, ExceptionHandlerVer02>();
			services.AddScoped<IExceptionHandlerFactory, ExceptionHandlerFactory>();

			//services.AddSingleton<IRedisCacheProvider, RedisCacheProvider>();
			//services.AddSingleton<ISingleConnectionRedisProvider<ServiceRedisCache>, RequestSingleConnectionRedisProvider>();

			services.AddScoped<IAuthenticationHandlerFactory, AuthenticationHandlerFactory>();
			services.AddScoped<INoAuthHandler, NoAuthHandler>();

			#endregion

			var context = BaseContext.CreateContext(new CurrentUser(), config, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/);
			SystemSettings.InitializeSettings(context.SystemSettings.First().EncryptionKey, _configuration);

			if (SystemSettings.RequestManagerOptions.EnableBuiltInProxy)
			{
				services.AddHostedService<GetAllQueuesHostedService>();
				services.AddSingleton<IGeneralListenerContainer, GeneralListenerContainer>();
			}

			#region HostedServices
			services.AddHostedService<LifetimeEventsHostedService>();
			//services.AddHostedService<ThrottleHostedService>();
			//services.AddHostedService<ReferenceNumberGeneratorHostedService>();
			#endregion

			#region ThrottleQuartz
			//services.AddSingleton<IJobFactory, SingletonKeyFactory>();
			//services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();

			//services.AddSingleton<RemoveExpireKeys>();
			//services.AddSingleton<ReferenceNumberGeneratorJob>();

			#endregion

			#region Kafka

			services.AddSingleton<InitiateKafka>();
			services.AddSingleton<IEventProcessor, EventProcessor>();
			//services.AddSingleton<IEventBusHandler, KafkaHandler>();
			services.AddSingleton<EventBusManagerContainer>();
			services.AddSingleton<EventBusManager>();
			#endregion

			//healthCheckBuilder.AddElasticsearch(GetElasticUris());

			services.AddSingleton<IScopedInstanceFactory, ScopedInstanceFactory>();

			services.AddSingleton(serviceProvider =>
			{

				var webHostEnvironment = serviceProvider.GetService<IWebHostEnvironment>();
				var nProcessID = Process.GetCurrentProcess().Id.ToString();
				var nodeId = Environment.MachineName + "/" + webHostEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;

				return new CurrentNodeIdProvider(nodeId);
			});

			services.AddSingleton<IClock, SystemClock>();

			#region eventDispatcher
			services.AddSingleton<IEventAggregator, EventAggregator>();
			services.AddSingleton<Core.Infra.EventDispatcher.IEventListener, Core.Infra.EventDispatcher.EventListener>();
			services.AddSingleton<IEventPublisher, EventPublisher>();
			#endregion

			RequestCacheBootstrapper.WireUp(services, _redisConfigurations, _redisCacheConfigurations);
			InfraAndDashboardCacheBootstrapper.WireUp(services, _redisConfigurations);

			services.AddScoped<BackendCacheService>();
			services.AddScoped<IBackendCacheServiceTimeCalculator, BackendCacheServiceTimeCalculator>();
			services.AddScoped<IBackendCacheService, BackendCacheServiceWithTimeCalculationDecorator>();

			CircuitBreakerBootstrapper.WireUp(services);

			DbConnectionBootstrapper.Wireup_Oracle_LoadBalancedPools(_dbConnectionOptions, services);
			DbConnectionBootstrapper.Wireup_Sql_LoadBalancedPools(_dbConnectionOptions, services);
			DbConnectionBootstrapper.Wireup_MySql_LoadBalancedPools(_dbConnectionOptions, services);

			services.AddSingleton(typeof(ValueAssigner));
			services.AddScoped<IObjectStorageManagement>(_ => new SqlObjectStorageManagement(context));

            services.AddNodeControlService(_configuration);

            services.AddSingleton<InfraAppSettingHandler>();
            services.AddSingleton<IAppSettingHandler, InfraAppSettingsHandler>();
            services.AddScoped<ITimeCalculator, TimeCalculator>();

			if (SystemSettings.RequestManagerOptions.EnableEmbededActiveMq)
			{
				services.AddHostedService<EmbededActiveMqService>();
			}
		}

		private static (ConectionStringDecoderEncoderDecoder, string) RegisterAndGetConnectionString(IServiceCollection services)
		{
			_dbConnectionOptions.Set(_configuration.GetSection("DbConnections").Get<DbConnectionOptions>());
			var connectionString = _configuration.GetConnectionString("ServiceBusContext");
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

		private static string GetElasticUris()
		{
			var result = "";
			var serilogSettings = new ConfigurationBuilder().AddJsonFile("serilogsettings.json", optional: true).Build();
			try
			{
				foreach (var item in serilogSettings.AsEnumerable())
				{
					if (!item.Key.Contains("Args:nodeUris"))
					{
						continue;
					}

					if (serilogSettings[item.Key.Replace("Args:nodeUris", "Name")] != "Elasticsearch")
					{
						continue;
					}

					result = item.Value;
					break;
				}
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;

		}
	}
}
