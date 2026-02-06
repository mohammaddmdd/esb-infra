using BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers;
using BTM.ApplicationService.Temp.Business;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using Serilog;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.BTM.ApplicationServices.Transactions;
using ServiceBus.ApiGateway.BTM.Ard.Jobs;
using ServiceBus.ApiGateway.BTM.Ard.Listeners.ArdListeners;
using ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocument;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.LoanSettlement;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Paya;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.PodPayaTransfer;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.ReceiveInstallmentPod;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna;
using ServiceBus.ApiGateway.BTM.EndpointLogs.Listeners;
//using StackExchange.Redis.Extensions.Core.Abstractions;
//using StackExchange.Redis.Extensions.Core.Configuration;
//using StackExchange.Redis.Extensions.Core.Implementations;
//using StackExchange.Redis.Extensions.Core;
//using StackExchange.Redis.Extensions.MsgPack;
using ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs;
using ServiceBus.ApiGateway.BTM.Handlers;
using ServiceBus.ApiGateway.BTM.JobBases.LogicProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ReverseInProgress.Listeners;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionExceptioListeners;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ORMProvider;
using ServiceBus.ORMProvider.Dapper;
using ServiceBus.ORMProvider.Dapper.Interfaces;
using ServiceBus.ORMProvider.DbTypes.MySql;
using ServiceBus.ORMProvider.DbTypes.Oracle;
using ServiceBus.ORMProvider.DbTypes.Sql;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ORMProvider.Models;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using ServiceBus.ApiGateway.Core.Business.Sso;
using ServiceBus.ApiGateway.Infra.Sso;
using HttpClientFactory = ServiceBus.ApiGateway.BTM.GeneralModels.HttpClientFactory;
using DotNet.Extensions.Configuration.Zookeeper;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;
using ServiceBus.JobProvider;
using ServiceBus.ApiGateway.BTM.Bootstraper;
using ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocForPasargadToPod;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.DynamicListeners;

namespace ServiceBus.ApiGateway.BTM
{
    public class Program
    {
        private static DbConnectionOptions _dbConnectionOptions = new DbConnectionOptions();
        //private static JObject _appsettings;
        private static IConfiguration _configuration;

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

			//var nodeControlManager = new NodeControlManager();
			//         string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
			//         var infraAppSettingHandler = new InfraAppSettingHandler();
			//         _appsettings = infraAppSettingHandler.GetInfraAppSettings(Constants.BTM, appVersion, GetIpAddress(), environment.IsDevelopment());
			_configuration = new ConfigurationBuilder()
					   //.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
					   //.SetBasePath(Directory.GetCurrentDirectory())
					   .AddJsonFile("hostsettings.json", optional: true)
					   .AddAllZookeeper(NodeType.Btm.ToString(), instance)
					   .AddEnvironmentVariables()
					   .AddCommandLine(args)
					   .Build();

            var serilogSettings = new ConfigurationBuilder()
                .AddJsonFile("serilogsettings.json", optional: true)
                .Build();

            var configs = new LoggerConfiguration()
                .Destructure.AsScalar<byte[]>()
                .ReadFrom.Configuration(serilogSettings)
                .Enrich.WithThreadId()
                .Enrich.FromLogContext()
                .CreateLogger();
            StaticLogger.Logger = configs;
            Log.Logger = configs;
            //Debugging.Log = Log.Logger;
            try
            {
                //Log.Information("+++++++++++++++++++++++++++++++++++ Starting up ++++++++++++++++++++++++++++++++");
                //Initialize();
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
				   .AddAllZookeeper(NodeType.Btm.ToString(), instance)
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
					services.SetupObservability(NodeType.Btm.ToString(), _configuration, loggerFactory);

                    (var key, var connectionString, var archiveSqlConnectionString, var decodPasswordInConnectionsString, var dbType) = GetConnectionString(hostContext, services);
                    TransactionsContext.SetConnectionString(connectionString, _configuration);

                    services.AddMemoryCache();
                    services.AddAutoMapper(typeof(Models.ContradictionsMapperProfile));
                    services.AddSingleton(_ => _configuration);

                    #region Scoped

                    services.AddScoped<TransactionsContext>(_ => { return new TransactionsContext(connectionString, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/); });
                    services.AddScoped<ArchiveSqlContext>(_ => { return new ArchiveSqlContext(archiveSqlConnectionString, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/); });

                    services.AddScoped<ITransactionApplicationServices, TransactionApplicationServices>();
                    services.AddScoped<IBtmGeneralReverseHandler, BtmGeneralReverseService>();
                    services.AddScoped<IReverseHandlerFactory, ReverseHandlerFactory>();

                    services.AddScoped(typeof(IServiceLogicProcessor<ReverseJobInfoOptions>), typeof(ReverseJobInfoLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<ArdJobOptions>), typeof(ArdLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<NotificationOptions>), typeof(NotificationLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<AsyncReqOptions>), typeof(AsyncReqLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<AsyncInquiryOptions>), typeof(AsyncInquiryLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<AsyncInquiryRegisterFileOptions>), typeof(AsyncInquiryRegisterFileLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<MultiNodeActivatorOptions>), typeof(NodeActivatorLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<GroupPaymentJobOptions>), typeof(GroupPaymentLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<PayaContradictionJobOptions>), typeof(PayaContradictionLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<SatnaContradictionJobOptions>), typeof(SatnaContradictionLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<IssueDocumentContradictionJobOptions>), typeof(IssueDocumentContradictionLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<PodPayaTransferContradictionJobOptions>), typeof(PodPayaTransferContradictionLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<ReceiveInstallmentPodContradictionJobOptions>), typeof(ReceiveInstallmentPodContradictionLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<LoanSettlementContradictionJobOptions>), typeof(LoanSettelmentContradictionLogicProcessor));
                    services.AddScoped(typeof(IServiceLogicProcessor<IssueDocForPasargadToPodContradictionJobOptions>), typeof(IssueDocForPasargadToPodContradictionLogicProcessor));

                    services.AddScoped<ISingleTransactionProcessor, SingleTransactionProcessor>();
                    services.AddScoped<ITransactionExceptionHandler, TransactionExceptionHandler>();

					services.AddScoped<BatchTransactionHandlerFactory>();
					services.AddScoped(typeof(IScopeLifeCycleMessageHandler<BatchTransaction>), typeof(BatchTransactionHandlerFactory));
					services.AddScoped(typeof(IScopeLifeCycleMessageHandler<DynamicMessage>), typeof(DynamicTransactionHandlerFactory));
                    services.AddScoped(typeof(IScopeLifeCycleMessageHandler<BatchTransaction>), typeof(BatchTransactionHandlerFactory));

                    services.AddScoped(typeof(IScopeLifeCycleMessageHandler<ReverseArdPaymentMessage>), typeof(ArdReverseHandler));
                    services.AddScoped(typeof(IScopeLifeCycleMessageHandler<ReverseJobMessage>), typeof(RevereJobInfoReverseHandler));

                    services.AddScoped<PayaContradictionService>();
                    services.AddScoped<SatnaContradictionService>();
                    services.AddScoped<PodPayaTransferContradictionService>();
                    services.AddScoped<ReceiveInstallmentPodContradictionService>();
                    services.AddScoped<LoanSettlementContradictionService>();
                    services.AddScoped<IssueDocForPasargadToPodContradictionService>();
                    services.AddScoped<IssueDocumentContradictionService>();

                    //services.AddScoped<SiaghContradictionService>();
                    //services.AddScoped<CardTransferContradictionService>();


                    services.AddScoped(typeof(IScopeLifeCycleMessageHandler<ReverseInProgressTransaction>), typeof(ReverseInProgressTransactionHandler));


                    #endregion

                    #region Singleton
                    DecodeAndRegisterDbConnectionOptions(hostContext, services, key, decodPasswordInConnectionsString);
                    //QueueConfiguration queueConfiguration = _appsettings.SelectToken("QueueConfiguration").JsonDeserializeWithSafeTime<QueueConfiguration>();
                    //services.AddSingleton<QueueConfiguration>();

                    var _contradictionOption = new ContradictionOption();
                    _contradictionOption.Set(_configuration.GetSection("ContradictionOption").Get<ContradictionOption>());
                    services.AddSingleton(_contradictionOption);

                    services.AddSingleton<IGeneralReverseManager, GeneralReverseManager>();
                    services.AddSingleton<IRequestManager, RequestManager>();
                    services.AddSingleton<IReverseHandler, ReverseHandler>();
                    //services.AddSingleton(hostContext.Configuration.GetSection("Redis").Get<RedisConfiguration>());
                    //services.AddSingleton<IRedisCacheClient, RedisCacheClient>();
                    //services.AddSingleton<IRedisCacheConnectionPoolManager, RedisCacheConnectionPoolManager>();
                    services.AddSingleton<INotifManager, NotifManager>();
                    //services.AddSingleton<ISerializer, MsgPackObjectSerializer>();
                    services.AddSingleton<IActiveMqListenToQueue, ActiveMqListenToQueue>();

					services.AddSingleton<TransactionListener>();
					services.AddSingleton<TransactionExListener>();
					services.AddSingleton<GeneralReverseListener>();
					services.AddSingleton<ArdListener>();
					services.AddSingleton<ReverseJobListener>();
					services.AddSingleton<EndpointLogsListener>();
					services.AddSingleton<ReverseInProgressListener>();
					services.AddScoped<DynamicListener>();

                    services.AddSingleton(typeof(IMessageListener<TransactionListener>), typeof(TransactionListener));
                    services.AddSingleton(typeof(IMessageListener<ReverseInProgressListener>), typeof(ReverseInProgressListener));
                    services.AddSingleton(typeof(IMessageListener<TransactionExListener>), typeof(TransactionExListener));
                    services.AddSingleton(typeof(IMessageListener<GeneralReverseListener>), typeof(GeneralReverseListener));
                    services.AddSingleton(typeof(IMessageListener<ArdListener>), typeof(ArdListener));
                    services.AddSingleton(typeof(IMessageListener<EndpointLogsListener>), typeof(EndpointLogsListener));
                    services.AddSingleton(typeof(IMessageListener<ReverseJobListener>), typeof(ReverseJobListener));

                    var _queueConfiguration = new QueueConfiguration();
                    _queueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
                    services.AddSingleton(_queueConfiguration);

                    services.AddSingleton<InterFace.IHttpClientFactory, HttpClientFactory>();

                    services.AddSingleton<IActiveMqHandler, ActiveMqHandler.ActiveMqHandler>();
                    services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
                    services.AddSingleton<IQueueRequestHandler, QueueRequestHandler>();
                    services.AddSingleton<ExternalRequestHandler.Interface.IActiveMqHandler, ExternalRequestHandler.Models.ActiveMqHandler>();
                    services.AddSingleton<IActiveMQExternalHandler, ActiveMQueueExternalHandler>();
                    services.AddSingleton<IActiveMqExternalCommon, ActiveMqExternalCommon>();
                    services.AddSingleton<RRMConfiguration>();
                    services.AddSingleton<JsonConvertConfigs>();


                    services.AddSingleton<IProcessReverseResponse, ProcessReverseResponse>();
                    services.AddSingleton<IProcessInquiryResponse, ProcessInquiryResponse>();


                    services.AddSingleton(typeof(ISingleThreadProcessor<ReverseJobInfoOptions>), typeof(ReverseJobInfoSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<ArdJobOptions>), typeof(ArdSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<AsyncReqOptions>), typeof(AsyncReqSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<AsyncInquiryOptions>), typeof(AsyncInquirySingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<AsyncInquiryRegisterFileOptions>), typeof(AsyncInquiryRegisterFileSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<MultiNodeActivatorOptions>), typeof(MultiNodeActivatorSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<NotificationOptions>), typeof(NotificationSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<GroupPaymentJobOptions>), typeof(GroupPaymentSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<PayaContradictionJobOptions>), typeof(PayaContradictionSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<SatnaContradictionJobOptions>), typeof(SatnaContradictionSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<IssueDocumentContradictionJobOptions>), typeof(IssueDocumentContradictionSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<PodPayaTransferContradictionJobOptions>), typeof(PodPayaTransferContradictionSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<ReceiveInstallmentPodContradictionJobOptions>), typeof(ReceiveInstallmentPodContradictionSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<LoanSettlementContradictionJobOptions>), typeof(LoanSettlementContradictionSingleThreadLogicProcessor));
                    services.AddSingleton(typeof(ISingleThreadProcessor<IssueDocForPasargadToPodContradictionJobOptions>), typeof(IssueDocForPasargadToPodContradictionSingleThreadLogicProcessor));


                    services.AddSingleton(typeof(ITimerRunner<AsyncReqOptions>), typeof(AsyncReqTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<AsyncInquiryOptions>), typeof(AsyncInquiryTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<AsyncInquiryRegisterFileOptions>), typeof(AsyncInquiryRegisterFileTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<ArdJobOptions>), typeof(ArdTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<ReverseJobInfoOptions>), typeof(ReverseJobInfoTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<MultiNodeActivatorOptions>), typeof(MultiNodeActivatoionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<NotificationOptions>), typeof(NotificationTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<GroupPaymentJobOptions>), typeof(GroupPaymentTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<PayaContradictionJobOptions>), typeof(PayaContradictionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<SatnaContradictionJobOptions>), typeof(SatnaContradictionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<IssueDocumentContradictionJobOptions>), typeof(IssueDocumentContradictionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<PodPayaTransferContradictionJobOptions>), typeof(PodPayaTransferContradictionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<ReceiveInstallmentPodContradictionJobOptions>), typeof(ReceiveInstallmentPodContradictionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<LoanSettlementContradictionJobOptions>), typeof(LoanSettlementContradictionTimerRunner));
                    services.AddSingleton(typeof(ITimerRunner<IssueDocForPasargadToPodContradictionJobOptions>), typeof(IssueDocForPasargadToPodContradictionTimerRunner));

                    services.AddJobManager<JobsBootstrapper>();
                    services.AddSingleton<ReverseJobInfoJob>();
                    services.AddSingleton<ArdManagerJob>();
                    services.AddSingleton<AsyncReqJob>();
                    services.AddSingleton<AsyncInquiryJob>();
                    services.AddSingleton<AsyncInquiryRegisterFileJob>();
                    services.AddSingleton<NotificationJob>();
                    services.AddSingleton<GroupPaymentManagerJob>();
                    services.AddSingleton<PayaContradictionManagerJob>();
                    services.AddSingleton<SatnaContradictionManagerJob>();
                    services.AddSingleton<IssueDocumentContradictionManagerJob>();
                    services.AddSingleton<PodPayaTransferContradictionManagerJob>();
                    services.AddSingleton<ReceiveInstallmentPodContradictionManagerJob>();
                    services.AddSingleton<LoanSettlementContradictionManagerJob>();
                    services.AddSingleton<IssueDocForPasargadToPodContradictionManagerJob>();

                    services.AddSingleton<ICurrentNodeStateHolder, CurrentNodeStateHolder>();
                    services.AddSingleton<NodeActiveRetainer>();
                    services.AddSingleton<JobEnroller>();

                    services.AddSingleton<IInitiateActiveMq, InitiateActiveMq>();

                    services.AddSingleton<SqlHandler>();
                    services.AddSingleton<MySqlHandler>();
                    services.AddSingleton<OracleHandler>();
                    services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
                    services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
                    services.AddSingleton<IDapperHandler, DapperHandler>();
                    services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

                    var subnotificationContainer = new SubNotificationContainer();
                    SubNotificationBootstrapper.BuildAndWireup(services, subnotificationContainer);
                    services.AddSingleton<ISubNotificationContainer>(sp => subnotificationContainer);

                    services.AddHostedService<MultiNodeJob>();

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

                    services.AddSingleton(_configuration.GetSection("DispatcherOptions").Get<DispatcherOptions>());
                    services.AddSingleton<ServiceBus.ApiGateway.Core.Business.IHttpClientFactory, ServiceBus.ApiGateway.Business.HttpClientFactory>();
                    services.AddScoped<ISsoTokensHandler, SsoTokensHandler>();

                    ConfigurationOptions(services);

                    #endregion

                    DbConnectionBootstrapper.Wireup_Oracle_LoadBalancedPools(_dbConnectionOptions, services);
                    DbConnectionBootstrapper.Wireup_Sql_LoadBalancedPools(_dbConnectionOptions, services);
                    DbConnectionBootstrapper.Wireup_MySql_LoadBalancedPools(_dbConnectionOptions, services);
                });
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
			_options.Queues.Set(_configuration.GetSection("Queues").Get<Queues>());
			_options.ContradictionOption.Set(_configuration.GetSection("ContradictionOption").Get<ContradictionOption>());
			_options.DispatcherOptions.Set(_configuration.GetSection("DispatcherOptions").Get<DispatcherOptions>());
			_options.ExternalQueueConfig.Set(_configuration.GetSection("ExternalQueueConfig").Get<ExternalQueueConfig>());
			_options.OAuthConfig.Set(_configuration.GetSection("OAuth").Get<SsoConfigurationDto>());
			_options.DynamicTransactionQueuesAsync.Set(_configuration.GetSection("DynamicTransactionQueuesAsync").Get<DynamicTransactionQueuesAsync>());
			_options.DynamicTransactionQueuesSync.Set(_configuration.GetSection("DynamicTransactionQueuesSync").Get<DynamicTransactionQueuesSync>());

            _options.UseDbHost = _configuration.GetValue<bool>("UseDbHost");
            _options.DbType = _configuration.GetValue<string>("DbType");

            services.AddSingleton(_options);
        }

        private static (string key, string connectionString, string archiveSqlConnectionString, bool decodPasswordInConnectionsString, string dbType) GetConnectionString(HostBuilderContext hostContext, IServiceCollection services)
        {
            var connectionString = string.Empty;
            var archiveSqlConnectionString = string.Empty;
            var dbType = _configuration.GetValue<string>("DbType");
            if (dbType.ToUpper() == "ORACLE")
                connectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("OracleWriteConnection");
            else if (dbType.ToUpper() == "SQL")
                connectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("WriteConnection");

            archiveSqlConnectionString = _configuration.GetSection("ConnectionStrings").GetValue<string>("ArchiveSqlConnection");

            var decodPasswordInConnectionsString = _configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
            if (!decodPasswordInConnectionsString)
                return (string.Empty, connectionString, archiveSqlConnectionString, decodPasswordInConnectionsString, dbType);

            var key = _configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
            var decoder = RegisterAndGetDecoder(services);
            var decodedConnectionString = decoder.Decode(connectionString, key);

            return (key, decodedConnectionString, archiveSqlConnectionString, decodPasswordInConnectionsString, dbType);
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

        private static void DecodeAndRegisterDbConnectionOptions(HostBuilderContext hostContext, IServiceCollection services, string key, bool decodPasswordInConnectionsString)
        {
            _dbConnectionOptions.Set(_configuration.GetSection("DbConnections").Get<DbConnectionOptions>());

            if (!decodPasswordInConnectionsString)
            {
                services.AddSingleton(_dbConnectionOptions);
                return;
            }

            var sp = services.BuildServiceProvider();
            var decoder = sp.GetService<ConectionStringDecoderEncoderDecoder>();
            _dbConnectionOptions.DecodeConnectionStrings(decoder, key);
            services.AddSingleton(_dbConnectionOptions);
        }
    }
}