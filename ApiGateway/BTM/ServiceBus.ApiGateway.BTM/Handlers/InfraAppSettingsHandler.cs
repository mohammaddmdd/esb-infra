using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.Core.Business.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace ServiceBus.ApiGateway.BTM.Handlers
{
    public class InfraAppSettingsHandler : IAppSettingHandler
    {
        private QueueConfiguration _queueConfiguration;
        private RedisConfigurations _redisConfigurations;
        private IServiceProvider _serviceProvider;
        private NodeControlUnitConfiguration _nodeControlUnit;
        private DbConnectionOptions _dbConnectionOptions;
        private ContradictionOption _contradictionOption;
        private Options _options;
        private readonly InfraAppSettingHandler _infraAppSettingHandler;
        private readonly IWebHostEnvironment _env;

        public InfraAppSettingsHandler(QueueConfiguration queueConfiguration,
			 RedisConfigurations redisConfigurations,
			NodeControlUnitConfiguration nodeControlUnit,
			IServiceProvider serviceProvider,
			DbConnectionOptions dbConnectionOptions,
			ContradictionOption contradictionOption,
			Options options,
            InfraAppSettingHandler infraAppSettingHandler,
            IWebHostEnvironment env)
		{
			_queueConfiguration = queueConfiguration;
			_redisConfigurations = redisConfigurations;
			_nodeControlUnit = nodeControlUnit;
			_serviceProvider = serviceProvider;
			_dbConnectionOptions = dbConnectionOptions;
            _contradictionOption = contradictionOption;
            _options = options;
            _infraAppSettingHandler = infraAppSettingHandler;
            _env = env;
        }


		public void Update(string appVersion, string ip)
		{
			//var appSettings = _infraAppSettingHandler.GetInfraAppSettings(Constants.BTM, appVersion, ip, _env.IsDevelopment());

   //         _contradictionOption.Set(JsonConvert.DeserializeObject<ContradictionOption>(appSettings.SelectToken("ContradictionOption").ToJsonWithSafeTime()));
   //         _queueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
   //         _nodeControlUnit.Set(JsonConvert.DeserializeObject<NodeControlUnitConfiguration>(appSettings.SelectToken("NodeControlUnit").ToJsonWithSafeTime()));
   //         _redisConfigurations.Set(JsonConvert.DeserializeObject<RedisConfigurations>(appSettings.SelectToken("RedisConfigurations").ToJsonWithSafeTime()));
   //         _dbConnectionOptions.Set(JsonConvert.DeserializeObject<DbConnectionOptions>(appSettings.SelectToken("DbConnections").ToJsonWithSafeTime()));
   //         _options.Cms.Set(JsonConvert.DeserializeObject<CmsConfiguration>(appSettings.SelectToken("Cms").ToJsonWithSafeTime()));
   //         _options.Core.Set(JsonConvert.DeserializeObject<CoreConfiguration>(appSettings.SelectToken("Core").ToJsonWithSafeTime()));
   //         _options.Simulator.Set(JsonConvert.DeserializeObject<SimulatorConfiguration>(appSettings.SelectToken("Simulator").ToJsonWithSafeTime()));
   //         _options.Btm.Set(JsonConvert.DeserializeObject<BtmConfiguration>(appSettings.SelectToken("Btm").ToJsonWithSafeTime()));
   //         _options.Esb.Set(JsonConvert.DeserializeObject<EsbConfiguration>(appSettings.SelectToken("Esb").ToJsonWithSafeTime()));
   //         _options.QueueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
   //         _options.Job.Set(JsonConvert.DeserializeObject<JobConfiguration>(appSettings.SelectToken("Job").ToJsonWithSafeTime()));
   //         _options.Queues.Set(JsonConvert.DeserializeObject<Queues>(appSettings.SelectToken("Queues").ToJsonWithSafeTime()));
			//_options.ContradictionOption.Set(JsonConvert.DeserializeObject<ContradictionOption>(appSettings.SelectToken("ContradictionOption").ToJsonWithSafeTime()));
			//_options.DispatcherOptions.Set(JsonConvert.DeserializeObject<DispatcherOptions>(appSettings.SelectToken("DispatcherOptions").ToJsonWithSafeTime()));
			//_options.UseDbHost = appSettings.SelectToken("UseDbHost").ToSafeBool();
			//_options.DbType = appSettings.SelectToken("DbType").ToString();
   //         _options.CommandTimeout = appSettings.SelectToken("CommandTimeout").ToSafeInt();
        }
    }
}
