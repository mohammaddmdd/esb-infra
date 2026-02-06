using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Utility;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System;

namespace ProxyApi.Models
{
	public class InfraAppSettingsHandler : IAppSettingHandler
	{
		private QueueConfiguration _queueConfiguration;
		private MailConnectionOptions _mailConnectionOptions;
		private RedisConfigurations _redisConfigurations;
		private FtpConnectionOptions _ftpConnectionOptions;
		private IServiceProvider _serviceProvider;
		private NodeControlUnitConfiguration _nodeControlUnit;
		private RRMConfiguration _rRMConfiguration;
		private JsonConvertConfigs _jsonConvertConfigs;
		private SftpConnectionOptions _sftpConnectionOptions;
		private EventBusOptions _eventBusOptions;
		private IncomingQFilter _incomingQFilter;
		private DbConnectionOptions _dbConnectionOptions;
		private readonly InfraAppSettingHandler _infraAppSettingHandler;
		private readonly IWebHostEnvironment _env;

		public InfraAppSettingsHandler(QueueConfiguration queueConfiguration,
			MailConnectionOptions mailConnectionOptions, RedisConfigurations redisConfigurations,
			FtpConnectionOptions ftpConnectionOptions,
			NodeControlUnitConfiguration nodeControlUnit, RRMConfiguration rRMConfiguration, JsonConvertConfigs jsonConvertConfigs,
			SftpConnectionOptions sftpConnectionOptions, EventBusOptions eventBusOptions, IncomingQFilter incomingQFilter,
			IServiceProvider serviceProvider, DbConnectionOptions dbConnectionOptions,
			InfraAppSettingHandler infraAppSettingHandler, IWebHostEnvironment env)
		{
			_queueConfiguration = queueConfiguration;
			_mailConnectionOptions = mailConnectionOptions;
			_redisConfigurations = redisConfigurations;
			_ftpConnectionOptions = ftpConnectionOptions;
			_nodeControlUnit = nodeControlUnit;
			_rRMConfiguration = rRMConfiguration;
			_jsonConvertConfigs = jsonConvertConfigs;
			_sftpConnectionOptions = sftpConnectionOptions;
			_eventBusOptions = eventBusOptions;
			_incomingQFilter = incomingQFilter;
			_serviceProvider = serviceProvider;
			_dbConnectionOptions = dbConnectionOptions;
			_infraAppSettingHandler = infraAppSettingHandler;
			_env = env;
		}


		public void Update(string appVersion, string ip)
		{
			//var appSettings = _infraAppSettingHandler.GetInfraAppSettings(Constants.ProxyApi, appVersion, ip, _env.IsDevelopment());

			//_queueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
			//_mailConnectionOptions.Set(JsonConvert.DeserializeObject<MailConnectionOptions>(appSettings.SelectToken("MailConnections").ToJsonWithSafeTime()));
			//_redisConfigurations.Set(JsonConvert.DeserializeObject<RedisConfigurations>(appSettings.SelectToken("RedisConfigurations").ToJsonWithSafeTime()));
			//_ftpConnectionOptions.Set(JsonConvert.DeserializeObject<FtpConnectionOptions>(appSettings.SelectToken("FtpConnections").ToJsonWithSafeTime()));
			//_nodeControlUnit.Set(JsonConvert.DeserializeObject<NodeControlUnitConfiguration>(appSettings.SelectToken("NodeControlUnit").ToJsonWithSafeTime()));
			//_rRMConfiguration.Set(JsonConvert.DeserializeObject<RRMConfiguration>(appSettings.SelectToken("RRMConfiguration").ToJsonWithSafeTime()));
			//_jsonConvertConfigs.Set(JsonConvert.DeserializeObject<JsonConvertConfigs>(appSettings.SelectToken("JsonConvertConfigs").ToJsonWithSafeTime()));
			//_sftpConnectionOptions.Set(JsonConvert.DeserializeObject<SftpConnectionOptions>(appSettings.SelectToken("SftpConnections").ToJsonWithSafeTime()));
			//_eventBusOptions.Set(JsonConvert.DeserializeObject<EventBusOptions>(appSettings.SelectToken("EventBusOptions").ToJsonWithSafeTime()));
			//_incomingQFilter.Set(JsonConvert.DeserializeObject<IncomingQFilter>(appSettings.SelectToken("IncomingQFilter").ToJsonWithSafeTime()));
			//_dbConnectionOptions.Set(JsonConvert.DeserializeObject<DbConnectionOptions>(appSettings.SelectToken("DbConnections").ToJsonWithSafeTime()));
		}
	}
}
