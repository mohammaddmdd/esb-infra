using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System;

namespace ServiceBus.ApiGateway.BTS.GeneralModels
{
	public class InfraAppSettingsHandler : IAppSettingHandler
	{
		private QueueConfiguration _queueConfiguration;
		private RedisConfigurations _redisConfigurations;
		private IServiceProvider _serviceProvider;
		private NodeControlUnitConfiguration _nodeControlUnit;
		private Options _options;
		private BTM.Domain.Options _domainOptions;
		private readonly InfraAppSettingHandler _infraAppSettingHandler;
		private readonly IWebHostEnvironment _env;

		public InfraAppSettingsHandler(QueueConfiguration queueConfiguration,
			 RedisConfigurations redisConfigurations,
			NodeControlUnitConfiguration nodeControlUnit,
			IServiceProvider serviceProvider, Options options,
			BTM.Domain.Options domainOptions,
			InfraAppSettingHandler infraAppSettingHandler,
			IWebHostEnvironment env)
		{
			_queueConfiguration = queueConfiguration;
			_redisConfigurations = redisConfigurations;
			_nodeControlUnit = nodeControlUnit;
			_serviceProvider = serviceProvider;
			_options = options;
			_domainOptions = domainOptions;
			_infraAppSettingHandler = infraAppSettingHandler;
			_env = env;
		}


		public void Update(string appVersion, string ip)
		{
			//var appSettings = _infraAppSettingHandler.GetInfraAppSettings(Constants.BTS, appVersion, ip, _env.IsDevelopment());

			//_queueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
			//_nodeControlUnit.Set(JsonConvert.DeserializeObject<NodeControlUnitConfiguration>(appSettings.SelectToken("NodeControlUnit").ToJsonWithSafeTime()));
			//_redisConfigurations.Set(JsonConvert.DeserializeObject<RedisConfigurations>(appSettings.SelectToken("RedisConfigurations").ToJsonWithSafeTime()));

			//_options.Cms.Set(JsonConvert.DeserializeObject<CmsConfiguration>(appSettings.SelectToken("Cms").ToJsonWithSafeTime()));
			//_options.Core.Set(JsonConvert.DeserializeObject<CoreConfiguration>(appSettings.SelectToken("Core").ToJsonWithSafeTime()));
			//_options.Simulator.Set(JsonConvert.DeserializeObject<SimulatorConfiguration>(appSettings.SelectToken("Simulator").ToJsonWithSafeTime()));
			//_options.Btm.Set(JsonConvert.DeserializeObject<BtmConfiguration>(appSettings.SelectToken("Btm").ToJsonWithSafeTime()));
			//_options.Esb.Set(JsonConvert.DeserializeObject<EsbConfiguration>(appSettings.SelectToken("Esb").ToJsonWithSafeTime()));
			//_options.QueueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
			//_options.Job.Set(JsonConvert.DeserializeObject<JobConfiguration>(appSettings.SelectToken("Job").ToJsonWithSafeTime()));
			//_options.UseDbHost = appSettings.SelectToken("UseDbHost").ToSafeBool();
			//_options.DbType = appSettings.SelectToken("DbType").ToString();

			//_domainOptions.Ard.Set(JsonConvert.DeserializeObject<BTM.Domain.Ard>(appSettings.SelectToken("Cms").ToJsonWithSafeTime()));
			//_domainOptions.Btm.Set(JsonConvert.DeserializeObject<BTM.Domain.BtmConfiguration>(appSettings.SelectToken("Btm").ToJsonWithSafeTime()));
			//_domainOptions.SymmetricKey = appSettings.SelectToken("SymmetricKey").ToString();
		}
	}
}
