using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Utility;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.IO;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Handler
{
	public class InfraAppSettingsHandler : IAppSettingHandler
	{
		private QueueConfiguration _queueConfiguration;
		private QueueRequestOption _queueRequestOption;
		private MailConnectionOptions _mailConnectionOptions;
		private RedisConfigurations _redisConfigurations;
		private RedisCacheConfigurations _redisCacheConfigurations;
		private DispatcherOptions _dispatcherOptions;
		private FlagOptions _flagOptions;
		private FtpConnectionOptions _ftpConnectionOptions;
		private CloudOptions _cloudOptions;
		private NodeControlUnitConfiguration _nodeControlUnit;
		private RRMConfiguration _rRMConfiguration;
		private JsonConvertConfigs _jsonConvertConfigs;
		private SftpConnectionOptions _sftpConnectionOptions;
		private EventBusOptions _eventBusOptions;
		private IncomingQFilter _incomingQFilter;
		private DbConnectionOptions _dbConnectionOptions;
		private SchemaRegistryOptions _schemaRegistryOptions;
		private ZipkinOptions _zipkinOptions;
		private readonly InfraAppSettingHandler _infraAppSettingHandler;
		private readonly IWebHostEnvironment _env;

		public InfraAppSettingsHandler(QueueConfiguration queueConfiguration, QueueRequestOption queueRequestOption,
			MailConnectionOptions mailConnectionOptions, RedisConfigurations redisConfigurations, RedisCacheConfigurations redisCacheConfigurations,
			DispatcherOptions dispatcherOptions, FlagOptions flagOptions, FtpConnectionOptions ftpConnectionOptions,
			NodeControlUnitConfiguration nodeControlUnit, RRMConfiguration rRMConfiguration, JsonConvertConfigs jsonConvertConfigs,
			SftpConnectionOptions sftpConnectionOptions, EventBusOptions eventBusOptions, IncomingQFilter incomingQFilter,
			DbConnectionOptions dbConnectionOptions, CloudOptions cloudOptions, SchemaRegistryOptions schemaRegistryOptions, ZipkinOptions zipkinOptions, InfraAppSettingHandler infraAppSettingHandler,
			IWebHostEnvironment env)
		{
			_queueConfiguration = queueConfiguration;
			//
			// _queueConfiguration.ConnectionUri = "failover:(tcp://127.0.0.1:12830)?transport.randomize=false&transport.maxReconnectAttempts=1&failover.initialReconnectDelay=1000&failover.maxReconnectDelay=100&failover.useExponentialBackoff=false&nested.connectionTimeout=0&nested.keepAlive=true&nested.closeTimeout=0&nested.useInactivityMonitor=false&nested.wireFormat.maxInactivityDuration=0";

			_queueRequestOption = queueRequestOption;
			_mailConnectionOptions = mailConnectionOptions;
			_redisConfigurations = redisConfigurations;
			_redisCacheConfigurations = redisCacheConfigurations;
			_dispatcherOptions = dispatcherOptions;
			_flagOptions = flagOptions;
			_ftpConnectionOptions = ftpConnectionOptions;
			_nodeControlUnit = nodeControlUnit;
			_rRMConfiguration = rRMConfiguration;
			_jsonConvertConfigs = jsonConvertConfigs;
			_sftpConnectionOptions = sftpConnectionOptions;
			_eventBusOptions = eventBusOptions;
			_incomingQFilter = incomingQFilter;
			_cloudOptions = cloudOptions;
			_dbConnectionOptions = dbConnectionOptions;
			_schemaRegistryOptions = schemaRegistryOptions;
			_zipkinOptions = zipkinOptions;
			_infraAppSettingHandler = infraAppSettingHandler;
			_env = env;
		}


		public void Update(string appVersion, string ip)
		{
			//var appSettings = _infraAppSettingHandler.GetInfraAppSettings(Constants.ESB, appVersion, ip, _env.IsDevelopment());

			//_queueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
			//_queueRequestOption.Set(JsonConvert.DeserializeObject<QueueRequestOption>(appSettings.SelectToken("QueueRequestOptions").ToJsonWithSafeTime()));
			//_mailConnectionOptions.Set(JsonConvert.DeserializeObject<MailConnectionOptions>(appSettings.SelectToken("MailConnections").ToJsonWithSafeTime()));
			//_redisConfigurations.Set(JsonConvert.DeserializeObject<RedisConfigurations>(appSettings.SelectToken("RedisConfigurations").ToJsonWithSafeTime()));
			//_redisCacheConfigurations.Set(JsonConvert.DeserializeObject<RedisCacheConfigurations>(appSettings.SelectToken("RedisCacheConfigurations").ToJsonWithSafeTime()));
			//_dispatcherOptions.Set(JsonConvert.DeserializeObject<DispatcherOptions>(appSettings.SelectToken("DispatcherOptions").ToJsonWithSafeTime()));
			//_flagOptions.Set(JsonConvert.DeserializeObject<FlagOptions>(appSettings.SelectToken("FlagOptions").ToJsonWithSafeTime()));
			//_ftpConnectionOptions.Set(JsonConvert.DeserializeObject<FtpConnectionOptions>(appSettings.SelectToken("FtpConnections").ToJsonWithSafeTime()));
			//_nodeControlUnit.Set(JsonConvert.DeserializeObject<NodeControlUnitConfiguration>(appSettings.SelectToken("NodeControlUnit").ToJsonWithSafeTime()));
			//_rRMConfiguration.Set(JsonConvert.DeserializeObject<RRMConfiguration>(appSettings.SelectToken("RRMConfiguration").ToJsonWithSafeTime()));
			//_jsonConvertConfigs.Set(JsonConvert.DeserializeObject<JsonConvertConfigs>(appSettings.SelectToken("JsonConvertConfigs").ToJsonWithSafeTime()));
			//_sftpConnectionOptions.Set(JsonConvert.DeserializeObject<SftpConnectionOptions>(appSettings.SelectToken("SftpConnections").ToJsonWithSafeTime()));
			//_eventBusOptions.Set(JsonConvert.DeserializeObject<EventBusOptions>(appSettings.SelectToken("EventBusOptions").ToJsonWithSafeTime()));
			//_incomingQFilter.Set(JsonConvert.DeserializeObject<IncomingQFilter>(appSettings.SelectToken("IncomingQFilter").ToJsonWithSafeTime()));
			//_dbConnectionOptions.Set(JsonConvert.DeserializeObject<DbConnectionOptions>(appSettings.SelectToken("DbConnections").ToJsonWithSafeTime()));
			//_cloudOptions.Update(JsonConvert.DeserializeObject<CloudOptions>(appSettings.SelectToken("CloudOptions").ToJsonWithSafeTime()));
			//_schemaRegistryOptions.Set(JsonConvert.DeserializeObject<SchemaRegistryOptions>(appSettings.SelectToken("SchemaRegistryOptions").ToJsonWithSafeTime()));
			//_zipkinOptions.Set(JsonConvert.DeserializeObject<ZipkinOptions>(appSettings.SelectToken("ZipkinOptions").ToJsonWithSafeTime()));

			////
			//// _queueConfiguration.ConnectionUri = "failover:(tcp://127.0.0.1:12830)?transport.randomize=false&transport.maxReconnectAttempts=1&failover.initialReconnectDelay=1000&failover.maxReconnectDelay=100&failover.useExponentialBackoff=false&nested.connectionTimeout=0&nested.keepAlive=true&nested.closeTimeout=0&nested.useInactivityMonitor=false&nested.wireFormat.maxInactivityDuration=0";
			//var _configuration = new ConfigurationBuilder()
			//	.AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(appSettings.ToJson()))).Build();
			//SystemSettings.UpdateSettings(_configuration);
		}
	}
}
