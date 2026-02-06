using DotNet.Extensions.Configuration.Zookeeper;
using infrastructures.configprovider;
using Infrastructures.CircuitBreaker.CacheProvider;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using NSwag;
using NSwag.Generation.Processors.Security;
using OfficeOpenXml;
using org.apache.zookeeper;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.ApiGateway.Infra.Cache.Bootstrapper;
using ServiceBus.ApiGateway.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Log;
using ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.ObjectStorage;
using ServiceBus.Dashboard.Api.Bootstraper;
using ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;
using ServiceBus.Dashboard.Api.Handlers;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.Middlewares;
using ServiceBus.Dashboard.Api.Problems;
using ServiceBus.Dashboard.Api.Resources;
using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;
using ServiceBus.Dashboard.Business.Services;
using ServiceBus.Dashboard.Core.Business;
using ServiceBus.Dashboard.Core.Business.Builder;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Dashboard.Infra.UserManagement;
using ServiceBus.JobProvider;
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
using StackExchange.Redis;
using System.Diagnostics;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using HttpClientFactory = ServiceBus.ApiGateway.Business.HttpClientFactory;
using IEventListener = ServiceBus.ApiGateway.Core.Infra.EventDispatcher.IEventListener;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;

namespace ServiceBus.Dashboard.Api
{
    public class Startup
	{
		public IConfiguration _configuration { get; }
		public IWebHostEnvironment HostingEnvironment { get; }
		private ConnectionMultiplexer _redis;
		private static JObject _appsettings;

		public Startup(IConfiguration configuration, IWebHostEnvironment hostingEnvironment)
		{
			_configuration = configuration;
			HostingEnvironment = hostingEnvironment;
		}

		public void ConfigureServices(IServiceCollection services)
		{
			string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();

			string _zone = string.Empty;
			if (!string.IsNullOrWhiteSpace(_configuration["ESB_Zone"]))
				_zone = _configuration["ESB_Zone"];
			else
				_zone = Environment.GetEnvironmentVariable("ESB_Zone");

			//var nodeControlManager = new NodeControlManager();
			//var infraAppSettingHandler = new InfraAppSettingHandler();
			//_appsettings = infraAppSettingHandler.GetInfraAppSettings(ApiGateway.Core.Business.Constants.DashboardApi, appVersion, GetIpAddress(), HostingEnvironment.IsDevelopment());

			string zookeeper = string.Empty;
			zookeeper = Environment.GetEnvironmentVariable("ESB_Zookeeper", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(zookeeper))
				zookeeper = Environment.GetEnvironmentVariable("ESB_Zookeeper");

			//var Configuration = new ConfigurationBuilder()
			//			//.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(_appsettings.ToJson())))
			//			//.AddZookeeper(option =>
			//			//{
			//			//	option.ConnectionString = zookeeper;
			//			//	option.ConnectionTimeout = 60000;
			//			//	option.RootPath = $"/{NodeType.DashboardApi}/default";
			//			//	option.SessionTimeout = 60000;
			//			//})
			//			.Build();
			//services.AddSingleton(_ => Configuration);

			JwtSettingOptions jwtSettingOptions = new JwtSettingOptions();
			jwtSettingOptions.Set(_configuration.GetSection(nameof(JwtSettingOptions)).Get<JwtSettingOptions>());

			WsdlSettingOptions wsdlSettingOptions = new WsdlSettingOptions();
			wsdlSettingOptions.Set(_configuration.GetSection(nameof(WsdlSettingOptions)).Get<WsdlSettingOptions>());

			MediatorsSettingOption mediatorsSettingOption = new MediatorsSettingOption();
			mediatorsSettingOption.Set(_configuration.GetSection(nameof(MediatorsSettingOption)).Get<MediatorsSettingOption>());

            var sp = services.BuildServiceProvider();
            var logger = sp.GetService<ILogger<DnsToIpConvertor>>();

            RedisConfigurations redisConfigurations = new RedisConfigurations();
			redisConfigurations.Set(_configuration.GetSection("RedisConfigurations").Get<RedisConfigurations>(), logger);

			RedisCacheConfigurations redisCacheConfigurations = new RedisCacheConfigurations();
			redisCacheConfigurations.Set(_configuration.GetSection("RedisCacheConfigurations").Get<RedisCacheConfigurations>(), logger);

			OAuthSettingOption oAuthSettingOption = new OAuthSettingOption();
			oAuthSettingOption.Set(_configuration.GetSection(nameof(OAuthSettingOption)).Get<OAuthSettingOption>());

			DispatcherOptions dispatcherOptions = new DispatcherOptions();
			dispatcherOptions.Set(_configuration.GetSection(nameof(DispatcherOptions)).Get<DispatcherOptions>());

			GeneralOptions generalOptions = new GeneralOptions();
			generalOptions.Set(_configuration.GetSection(nameof(GeneralOptions)).Get<GeneralOptions>());

			SendSMSOptions sendSMSOptions = new SendSMSOptions();
			sendSMSOptions.Set(_configuration.GetSection(nameof(SendSMSOptions)).Get<SendSMSOptions>());

			SendMailOptions sendMailOptions = new SendMailOptions();
			sendMailOptions.Set(_configuration.GetSection(nameof(SendMailOptions)).Get<SendMailOptions>());

			SwaggerOption swaggerOption = new SwaggerOption();
			swaggerOption.Set(_configuration.GetSection(nameof(SwaggerOption)).Get<SwaggerOption>());

			DeploymentOption deploymentOption = new DeploymentOption();
			deploymentOption.Set(_configuration.GetSection(nameof(DeploymentOption)).Get<DeploymentOption>());

			ContradictionOption contradictionOption = new ContradictionOption();
			contradictionOption.Set(_configuration.GetSection(nameof(ContradictionOption)).Get<ContradictionOption>());

			CircuitBreakerConfigurations circuitBreakerConfigurations = new CircuitBreakerConfigurations();
			circuitBreakerConfigurations.Set(_configuration.GetSection(nameof(CircuitBreakerConfigurations)).Get<CircuitBreakerConfigurations>());

			circuitBreakerConfigurations.FailureHttpStatusCodes = CircuitBreakerFailureHttpStatusCodeExtractor.Extract(circuitBreakerConfigurations.FailureHttpStatusCodesStr);

			QueueConfiguration queueConfiguration = new QueueConfiguration();
			queueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());

			services.AddControllers().AddJsonOptions(jsonOptions =>
			{
				jsonOptions.JsonSerializerOptions.PropertyNamingPolicy = null;
			})
		   .AddNewtonsoftJson(options =>
				options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
			 )
			.AddOData(opt => opt.Count().Filter().Expand().Select().OrderBy().SetMaxTop(10)
			)
			;

			//EntityFrameworkProfiler.Initialize();

			// ===== Add DbContext ========
			ConectionStringDecoderEncoderDecoder decoder = GetDecoder(services);
			var connectionStringDecodeKey = _configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
			var decodPasswordInConnectionsString = _configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
			var dbType = _configuration.GetSection("ConnectionStrings").GetValue<string>("DbType");
			var commandTimeout = Convert.ToInt32(_configuration.GetSection("CommandTimeout")?.Value);

			RegisterDbConnectionOptionsAndDecodeConnectionStrings(connectionStringDecodeKey, decoder, services, _configuration, decodPasswordInConnectionsString, dbType);
			var connectionString = ConfigurationRootExtension.GetConnectionString((IConfigurationRoot)_configuration, decoder, decodPasswordInConnectionsString);

			services.AddScoped<ICurrentUserId, CurrentUserId>();

			UserManagementDbOptions dbOptions = GetUserManagementDbOptions(_configuration, decoder, decodPasswordInConnectionsString);

			services.AddScoped(sp =>
			{
				var currentUserId = sp.GetRequiredService<ICurrentUserId>();

				return BaseUserManagementContext.CreateInstance(dbOptions, currentUserId, dbType, connectionString, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/, commandTimeout);
			});

			if (dbType.ToUpper() == "ORACLE")
			{
				//services.AddDbContext<OracleUserManagementContext>();
				//services.AddScoped(_ => { return new OracleUserManagementContext(connectionString); });
				services.AddIdentity<User, Core.Business.Entities.Role>(options =>
				{
					options.Password.RequireLowercase = false;
					options.Password.RequireUppercase = false;
					options.Password.RequireNonAlphanumeric = false;
					options.Password.RequireDigit = false;
				})
					.AddErrorDescriber<FaCustomIdentityErrorDescriber>()
					.AddEntityFrameworkStores<BaseUserManagementContext>()
					.AddDefaultTokenProviders();
			}
			else if (dbType.ToUpper() == "SQL")
			{
				services.AddScoped(sp =>
				{
					var currentUserId = sp.GetRequiredService<ICurrentUserId>();

					return new UserManagementContext(dbOptions, currentUserId, connectionString);
				});

				services.AddIdentity<User, Core.Business.Entities.Role>(options =>
				{
					options.Password.RequireLowercase = false;
					options.Password.RequireUppercase = false;
					options.Password.RequireNonAlphanumeric = false;
					options.Password.RequireDigit = false;
				})
					.AddErrorDescriber<FaCustomIdentityErrorDescriber>()
					.AddEntityFrameworkStores<BaseUserManagementContext>()
					.AddDefaultTokenProviders();
			}
			else
				throw new ApplicationException("Invalid DbType Setting");


			ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
			//services.AddDynamicAuthorization<UserManagementContext>(options => options.DefaultAdminUser = "");

			// ===== Add Swagger =====

			//services.AddSwaggerDocument();
			services.AddSwaggerDocument(config =>
			{
				config.PostProcess = document =>
				{
					document.Info.Version = "v1";
					document.Info.Title = "Dashboard API";
					document.Info.Description = "ESB Dashboard APi";
				};
				config.AddSecurity("Bearer", Enumerable.Empty<string>(), new NSwag.OpenApiSecurityScheme
				{
					Type = OpenApiSecuritySchemeType.ApiKey,
					Name = "Authorization",
					In = OpenApiSecurityApiKeyLocation.Header,
					Description = "Copy 'Bearer ' + valid JWT token into field",
				});
				config.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("Bearer"));
			});

			#region Swagger
			//services.AddSwaggerGen(c =>
			//{
			//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DashboardAPi", Version = "v1" });

			//    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
			//    {
			//        In = ParameterLocation.Header,
			//        Description = "Copy 'Bearer ' + valid JWT token into field",
			//        Name = "Authorization",
			//        Type = SecuritySchemeType.ApiKey
			//    });
			//    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
			//       {
			//         new OpenApiSecurityScheme
			//         {
			//           Reference = new OpenApiReference
			//           {
			//             Type = ReferenceType.SecurityScheme,
			//             Id = "Bearer"
			//           }
			//          },
			//          new string[] { }
			//        }
			//      });

			//}); 
			#endregion

			MediatorManagerService.SetAppVersion(appVersion);

			// ===== Add Jwt Authentication ========
			JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

			services.AddLocalization();

			services.AddMvc(options =>
			{
				options.Filters.Add(new AuthorizeFilter());
			})
			//.AddApiExplorer()
			// .AddJsonFormatters()
			.SetCompatibilityVersion(CompatibilityVersion.Version_2_1)
			.AddDataAnnotationsLocalization(options =>
			{
				options.DataAnnotationLocalizerProvider = (type, factory) =>
					factory.Create(typeof(SharedResource));
			})
			.AddMvcOptions(options =>
			{
				options.Filters.Add(new ProducesAttribute("application/json"));
				//options.InputFormatters.RemoveType<JsonPatchInputFormatter>();
			});

			services.AddMvcCore(options =>
			{
				options.Filters.Add(new AuthorizeFilter());
			})
			.AddApiExplorer()
			.AddAuthorization()
			.AddCors()
			.AddDataAnnotations()
			.SetCompatibilityVersion(CompatibilityVersion.Version_3_0);


			services.AddJwtAuthentication(jwtSettingOptions);

			services.Configure<ApiBehaviorOptions>(options =>
			{
				options.InvalidModelStateResponseFactory = context =>
				{
					IStringLocalizer stringLocalizer = context.HttpContext.RequestServices.GetService<IStringLocalizer<SharedResource>>();
					ValidationProblemDetails problemDetails = new ModelValidationProblemDetails(stringLocalizer, context.ModelState)
					{
						Instance = context.HttpContext.Request.Path
					};

					return new ProblemDetailsResult(problemDetails);
				};
			});

			SuperAdmin superAdmin = new SuperAdmin();

			services.AddAutoMapper(typeof(Startup));

			services.AddCors();

			// Application Services
			services.AddScoped<ICustomerService, CustomerService>();
			services.AddScoped<IInvoiceService, InvoiceService>();
			services.AddScoped<IClientService, ClientService>();
			services.AddScoped<IMediatorService, MediatorService>();
			services.AddScoped<IRegexRollService, RegexRollService>();
			services.AddScoped<IModuleService, ModuleService>();
			services.AddScoped<ISwaggerService, SwaggerService>();
			services.AddScoped<IModuleApiService, ModuleApiService>();
			services.AddScoped<IEndpointService, EndpointService>();
			services.AddScoped<IModuleEndpointService, ModuleEndpointService>();
			services.AddScoped<ISubscriptionApiService, SubscriptionApiService>();
			services.AddScoped<ISubscriptionService, SubscriptionService>();
			services.AddScoped<ISubscriptionApiPriceService, SubscriptionApiPriceService>();
			services.AddScoped<IResultMessageService, ResultMessageService>();
			services.AddScoped<IMsgMappingService, MsgMappingService>();
			services.AddScoped<IClientInfoServiceMappingService, ClientInfoServiceMappingService>();
			services.AddScoped<IClientInfoAccessService, ClientInfoAccessService>();
			services.AddScoped<IAppSettingService, AppSettingService>();
			services.AddScoped<IStaticValueService, StaticValueService>();
			services.AddScoped<IAMQueueService, AMQueueService>();
			services.AddScoped<IThrottleService, ThrottleService>();
			services.AddScoped<IThrottleExceptionFactory, ThrottleExceptionFactory>();
			services.AddScoped<ICircuitBreakerService, CircuitBreakerService>();
			services.AddScoped<ICircuitBreakerExceptionFactory, CircuitBreakerExceptionFactory>();
			services.AddScoped<IQueueExecutorZoneService, QueueExecutorZoneService>();
			services.AddScoped<IBankBinService, BankBinService>();
			//services.AddSingleton<ServiceBus.ApiGateway.ExternalRequestHandler.Interface.IActiveMqHandler, ServiceBus.ApiGateway.ExternalRequestHandler.Models.ActiveMqHandler>();
			//services.AddSingleton<IActiveMqExternalCommon, ActiveMqExternalCommon>();
			services.AddSingleton<QueueConfiguration>(queueConfiguration);
			services.AddSingleton<IActiveMqDynamicHandler, ActiveMqDynamicHandler>();
			services.AddScoped<IModuleApiPostmanService, ModuleApiPostmanService>();
			services.AddScoped<IGridRequestQueryMaker, GridRequestQueryMaker>();
			services.AddScoped<IBulkUpdateFieldService, BulkUpdateFieldService>();

			//services.AddOData();

			services.AddMvcCore(options =>
			{
				foreach (var outputFormatter in options.OutputFormatters.OfType<ODataOutputFormatter>().Where(_ => _.SupportedMediaTypes.Count == 0))
				{
					outputFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/prs.odatatestxx-odata"));
				}
				foreach (var inputFormatter in options.InputFormatters.OfType<ODataInputFormatter>().Where(_ => _.SupportedMediaTypes.Count == 0))
				{
					inputFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/prs.odatatestxx-odata"));
				}
			});

			if (dbType.ToUpper() == "ORACLE")
			{
				var connectionStringOfTransactionsCtx_Oracle = _configuration.GetConnectionString("OracleConnectionString");
				if (!decodPasswordInConnectionsString)
					services.AddScoped<TransactionsContext>(_ => { return new TransactionsContext(connectionStringOfTransactionsCtx_Oracle, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/); });
				else
					services.AddScoped<TransactionsContext>(_ => { return new TransactionsContext(decoder.Decode(connectionStringOfTransactionsCtx_Oracle, connectionStringDecodeKey), null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/); });
			}
			else if (dbType.ToUpper() == "SQL")
			{
				var connectionStringOfTransactionsCtx = _configuration.GetConnectionString("TransactionsContextRead");
				if (!decodPasswordInConnectionsString)
					services.AddScoped<TransactionsContext>(_ => { return new TransactionsContext(connectionStringOfTransactionsCtx, null); });
				else
					services.AddScoped<TransactionsContext>(_ => { return new TransactionsContext(decoder.Decode(connectionStringOfTransactionsCtx, connectionStringDecodeKey), null); });
			}

			services.AddScoped<BaseContext>(sp =>
			{
				ICurrentUser currentUser = sp.GetService<ICurrentUser>();
				var customRoot = ((ConfigurationRoot)_configuration).CreateCustomConfig(decoder, decodPasswordInConnectionsString);

				var dbContext = BaseContext.CreateContext(currentUser, customRoot, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/);
				if (generalOptions.CommandTimeout != null)
					dbContext.Database.SetCommandTimeout(generalOptions.CommandTimeout);

				return dbContext;
			});


			services.AddScoped<IDashboardCacheService, DashboardCacheService>();
			services.AddScoped<IRestApiHelper, RestApiHelper>();
			//services.AddScoped<ISoapApiHelper, SoapApiHelper>();
			services.AddSingleton<IValidationAttributeAdapterProvider, CustomValidationAttributeAdapterProvider>();
			services.AddSingleton<IControllerDiscoveryService, ControllerDiscoveryService>();
			services.AddTransient<IDynamicAuthorizationBuilder, DynamicAuthorizationBuilder>();
			services.AddScoped<IRegexRollExceptionFactory, RegexRollExceptionFactory>();
			services.AddScoped<IModuleExceptionFactory, ModuleExceptionFactory>();
			services.AddScoped<IEndpointExceptionFactory, EndpointExceptionFactory>();
			services.AddScoped<IMediatorRegexExceptionFactory, MediatorRegexExceptionFactory>();
			services.AddScoped<IModuleApiStepsExceptionFactory, ModuleApiStepsExceptionFactory>();
			services.AddScoped<IModuleApiRegexExceptionFactory, ApiRegexExceptionFactory>();
			services.AddScoped<IModuleApiCacheItemExceptionFactory, ModuleApiCacheItemExceptionFactory>();
			services.AddScoped<IMediatorExceptionFactory, MediatorExceptionFactory>();
			services.AddScoped<IPostmanExceptionFactory, PostmanExceptionFactory>();
			services.AddScoped<IModuleEndpointExceptionFactory, ModuleEndpointExceptionFactory>();
			services.AddScoped<IModuleApiExceptionFactory, ModuleApiExceptionFactory>();
			services.AddScoped<ICustomerExceptionFactory, CustomerExceptionFactory>();
			services.AddScoped<IClientExceptionFactory, ClientExceptionFactory>();
			services.AddScoped<ISubscriptionExceptionFactory, SubscriptionExceptionFactory>();
			services.AddScoped<IInvoiceExceptionFactory, InvoiceExceptionFactory>();
			services.AddScoped<IAccountExceptionFactory, AccountExceptionFactory>();
			services.AddScoped<IResultMessageExceptionFactory, ResultMessageExceptionFactory>();
			services.AddScoped<IMsgMappingExceptionFactory, MsgMappingExceptionFactory>();
			services.AddScoped<ICurrentUser, CurrentUser>();
			services.AddScoped<IClientInfoServiceMappingExceptionFactory, ClientInfoServiceMappingExceptionFactory>();
			services.AddScoped<IClientInfoAccessExceptionFactory, ClientInfoAccessExceptionFactory>();
			services.AddScoped<IScopeService, ScopeService>();
			services.AddScoped<IScopeExceptionFactory, ScopeExceptionFactory>();
			services.AddScoped<IBusinessRuleService, BusinessRuleService>();
			services.AddScoped<IBusinessRuleExceptionFactory, BusinessRuleExceptionFactory>();
			services.AddScoped<IBankService, BankService>();
			services.AddScoped<IModuleApiInputOutputTypeExceptionFactory, ApiInputOutputTypeExceptionFactory>();
			services.AddTransient<IAccountService, AccountService>();
			services.AddTransient<IRoleService, RoleService>();
			services.AddScoped<IAppSettingExceptionFactory, AppSettingExceptionFactory>();
			services.AddScoped<IModuleApiAppSettingExceptionFactory, ModuleApiAppSettingExceptionFactory>();
			services.AddScoped<IModuleApiStepClientExceptionFactory, ModuleApiStepClientExceptionFactory>();
			services.AddScoped<IStaticValueExceptionFactory, StaticValueExceptionFactory>();
			services.AddScoped<IAMQueueExceptionFactory, AMQueueExceptionFactory>();
			services.AddScoped<IEventBusTopicService, EventBusTopicService>();
			services.AddScoped<IEventBusTopicExceptionFactory, EventBusTopicExceptionFactory>();
			services.AddScoped<ISwaggerService, SwaggerService>();
			//services.AddScoped<IInfraAppSettingService, InfraAppSettingService>();
			services.AddScoped<IInfraAppSettingExceptionFactory, InfraAppSettingExceptionFactory>();
			services.AddScoped<IBankVersionExceptionFactory, BankVersionExceptionFactory>();
			services.AddScoped<IBankVersionService, BankVersionService>();
			services.AddScoped<IBulkUpdateEnabledFieldExceptionFactory, BulkUpdateEnabledFieldExceptionFactory>();
			services.AddScoped<IHistoryService, HistoryService>();
			services.AddScoped<PayaContradictionService>();
			services.AddScoped<SatnaContradictionService>();
			services.AddScoped<IssueDocumentContradictionService>();
			services.AddScoped<SiaghContradictionService>();
			services.AddScoped<CardTransferContradictionService>();
			services.AddSingleton(jwtSettingOptions);
			services.AddSingleton(wsdlSettingOptions);
			services.AddSingleton(mediatorsSettingOption);
			services.AddSingleton(oAuthSettingOption);
			services.AddSingleton(dispatcherOptions);
			services.AddSingleton(generalOptions);
			services.AddSingleton(sendSMSOptions);
			services.AddSingleton(sendMailOptions);
			services.AddSingleton(swaggerOption);
			services.AddSingleton(deploymentOption);
			services.AddSingleton(superAdmin);
			services.AddSingleton(circuitBreakerConfigurations);
			services.AddSingleton<ICircuitBreakerRepository, CircuitBreakerRepository>();
			services.AddSingleton<IDashboardCircuitBreakerCacheProvider, CircuitBreakerRedisCacheProvider>();
			services.AddSingleton<SqlHandler>();
			services.AddSingleton<MySqlHandler>();
			services.AddSingleton<OracleHandler>();
			services.AddSingleton<IDbRequestHandlerServiceResolver, DbRequestHandlerServiceResolver>();
			services.AddSingleton<IDataBaseEngineHandler, DataBaseEngineHandler>();
			services.AddSingleton<IDapperHandler, DapperHandler>();
			services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
			services.AddSingleton<ICircuitBreakerFactory, CircuitBreakerFactory>();
			services.AddSingleton<IScopedInstanceFactory, ScopedInstanceFactory>();
			services.AddSingleton<IEventAggregator, EventAggregator>();
			services.AddSingleton<IEventListener, EventListener>();
			services.AddSingleton<IEventPublisher, EventPublisher>();
			services.AddSingleton<IClock, SystemClock>();
			services.AddScoped<IBankBinExceptionFactory, BankBinExceptionFactory>();
			services.AddScoped<INodeExceptionFactory, NodeExceptionFactory>();
			services.AddScoped<INodeService, NodeService>();
			services.AddSingleton<IInitiateActiveMq, InitiateActiveMq>();

			services.AddSingleton<InfraAppSettingHandler>();
			services.AddSingleton<IAppSettingHandler, InfraAppSettingsHandler>();

			//services.AddSingleton<IJobFactory, SingletonKeyFactory>();
			//services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();

			services.AddSingleton<RealtimeCominucation>();
			services.AddSingleton<NexusServiceManager>();
			services.AddSingleton<NodeControlManager>();
			services.AddSingleton(serviceProvider =>
			{

				var webHostEnvironment = serviceProvider.GetService<IWebHostEnvironment>();
				var nProcessID = Process.GetCurrentProcess().Id.ToString();
				var nodeId = Environment.MachineName + "/" + webHostEnvironment.ApplicationName.Split('.').LastOrDefault() + "/" + nProcessID;

				return new CurrentNodeIdProvider(nodeId);
			});
			services.AddSingleton(contradictionOption);
			services.AddMemoryCache();

			services.AddSingleton(redisConfigurations);
			InfraAndDashboardCacheBootstrapper.WireUp(services, redisConfigurations);

			services.AddSingleton(redisCacheConfigurations);
			RequestCacheBootstrapper.WireUp(services, redisConfigurations, redisCacheConfigurations, true);

			services.AddSingleton<IHttpClientFactory, HttpClientFactory>();
			services.AddScoped<IGlobalRequestManager, GlobalRequestManager>();
			services.AddScoped<IOAuthService, OAuthService>();
			services.AddScoped<IClientBusinessRuleAccessService, ClientBusinessRuleAccessService>();
			services.AddScoped<IClientBusinessRuleAccessExceptionFactory, ClientBusinessRuleAccessExceptionFactory>();
			services.AddScoped(typeof(ICircuitBreakerConfigableLogger<>), typeof(CircuitBreakerConfigableLogger<>));
			services.AddSingleton<ICircuitBreakerConfigableLoggerFactory>(sp =>
			{
				var instanceFacory = sp.GetService<IScopedInstanceFactory>();
				return new CircuitBreakerConfigableLoggerFactory(instanceFacory, ConfigableLoggerType.Dashoard);
			});

			services.AddJobManager<JobsBootstrapper>();

            services.AddAuthorization();
			services.AddScoped<IObjectStorageManagement, SqlObjectStorageManagement>();

			if (decodPasswordInConnectionsString)
			{
				var key = _configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
				var encodedConnectionString = string.Empty;
				if (dbType.ToUpper() == "ORACLE")
					encodedConnectionString = _configuration.GetConnectionString("OracleConnectionString");
				else if (dbType.ToUpper() == "SQL")
					encodedConnectionString = _configuration.GetConnectionString("ServiceBusContext");

				var decodedConnectionString = decoder.Decode(encodedConnectionString, key);
				QueueExecutorZoneManager.Initial(decodedConnectionString, dbType.ToUpper());
			}
			else
			{
				if (dbType.ToUpper() == "ORACLE")
					QueueExecutorZoneManager.Initial(_configuration.GetConnectionString("OracleConnectionString"), "ORACLE");
				else if (dbType.ToUpper() == "SQL")
					QueueExecutorZoneManager.Initial(_configuration.GetConnectionString("ServiceBusContext"), "SQL");
			}

			#region jolokia config


			var jolokiaConfig = new JolokiaConfiguration();
			jolokiaConfig.Update(_configuration.GetSection("JolokiaConfiguration").Get<JolokiaConfiguration>());

			jolokiaConfig.Token = Convert.ToBase64String(Encoding.UTF8.GetBytes(jolokiaConfig.UserName + ":" + jolokiaConfig.PassWord));
			services.AddSingleton(jolokiaConfig);
			services.AddScoped<ITransactionsFailedToProcessOverQueueService, TransactionsFailedToProcessOverQueueService>();
			#endregion


			//QueueExecutorZoneManager.Initial(connectionString);
			services.AddSignalR();
			services.AddResponseCompression(opts =>
			{
				opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
				   new[] { "application/octet-stream" });
			});
		}

		private static ConectionStringDecoderEncoderDecoder GetDecoder(IServiceCollection services)
		{
			services.AddSingleton<IAesCryptography, AesCryptography>();
			var sp = services.BuildServiceProvider();
			var aesCryptography = sp.GetService<IAesCryptography>();
			var logger = sp.GetService<ILogger<ConectionStringDecoderEncoderDecoder>>();
			var decoder = new ConectionStringDecoderEncoderDecoder(aesCryptography, logger);
			services.AddSingleton(decoder);
			return decoder;
		}

		private void RegisterDbConnectionOptionsAndDecodeConnectionStrings(string key, ConectionStringDecoderEncoderDecoder decoder, IServiceCollection services, IConfiguration configuration, bool decodPasswordInConnectionsString, string dbType)
		{
			var dbConnectionOptions = new DbConnectionOptions();
			dbConnectionOptions.Set(_configuration.GetSection("DbConnections").Get<DbConnectionOptions>());

			if (decodPasswordInConnectionsString)
				dbConnectionOptions.DecodeConnectionStrings(decoder, key);

			services.AddSingleton(_ => dbConnectionOptions);

			DbConnectionBootstrapper.Wireup_Oracle_LoadBalancedPools(dbConnectionOptions, services);
			DbConnectionBootstrapper.Wireup_Sql_LoadBalancedPools(dbConnectionOptions, services);
			DbConnectionBootstrapper.Wireup_MySql_LoadBalancedPools(dbConnectionOptions, services);

		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.

		public void Configure(IApplicationBuilder app, NodeControlManager nodeControlManager, NodeControlUnitConfiguration nodeControlUnitConfiguration, IInitiateActiveMq initiateActiveMq,
			DispatcherOptions dispatcherOptions, IJobBootstrapper jobsBootstrapper)
		{
			if (HostingEnvironment.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
				//app.UseSwagger();
				//app.UseSwaggerUI(c =>
				//{
				//    c.EnableFilter();
				//    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DashboardAPi v1");
				//});
			}

			app.UseOpenApi();
			app.UseSwaggerUi();

			var supportedCultures = new List<CultureInfo>
					{
						new CultureInfo("fa-IR"),
						new CultureInfo("en-US")
					};

			app.UseRequestLocalization(new RequestLocalizationOptions
			{
				DefaultRequestCulture = new RequestCulture("en-US", "fa-IR"),
				SupportedUICultures = supportedCultures,
				RequestCultureProviders = null
			});

			app.UseCors(options => options.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod());

			app.UseExceptionHandler(handlerApp =>
			{
				handlerApp.UseCors(config =>
				{
					config
					.AllowAnyOrigin()
					.AllowAnyHeader()
					.AllowAnyMethod();
				});
				handlerApp.UseMiddleware<ProblemDetailsMiddleware>();
			});

			app.UseHttpsRedirection();

			app.UseRouting();

			app.UseAuthentication();
			app.UseAuthorization();
			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllers();
				//endpoints.EnableDependencyInjection(); // Add this new line
				//endpoints.Select().Expand().Filter().OrderBy().Count().SkipToken().MaxTop(20); // Add this new line
				endpoints.MapHub<RealtimeCominucation>("/rc");
			});

			string appVersion = Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString();
			nodeControlManager.InitNode(NodeType.DashboardApi, QueueExecutorZoneManager.Deserialize(dispatcherOptions.CurrentZone), appVersion, nodeControlUnitConfiguration, initiateActiveMq);
			
			jobsBootstrapper.Wireup();

			initiateActiveMq.Init();

		}

		private static UserManagementDbOptions GetUserManagementDbOptions(IConfiguration Configuration, ConectionStringDecoderEncoderDecoder decoder, bool decodPasswordInConnectionsString)
		{
			var customRoot = ((ConfigurationRoot)Configuration).CreateCustomConfig(decoder, decodPasswordInConnectionsString);
			UserManagementDbOptions dbOptions = new()
			{
				DbType = customRoot.DbType,
				SkippedEntities = customRoot.HistoryOptions.SkippedEntities,
				SkippedProps = customRoot.HistoryOptions.SkippedProps
			};
			return dbOptions;
		}
	}
}