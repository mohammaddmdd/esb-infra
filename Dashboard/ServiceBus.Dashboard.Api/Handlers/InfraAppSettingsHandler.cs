using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.Dashboard.Core.Business.Options;

namespace ServiceBus.Dashboard.Api.Handlers
{
    public class InfraAppSettingsHandler : IAppSettingHandler
    {
        private QueueConfiguration _queueConfiguration;
        private RedisConfigurations _redisConfigurations;
        private NodeControlUnitConfiguration _nodeControlUnitConfiguration;
        private DbConnectionOptions _dbConnectionOptions;
        private JwtSettingOptions _jwtSettingOptions;
        private WsdlSettingOptions _wsdlSettingOptions;
        private MediatorsSettingOption _mediatorsSettingOption;
        private RedisCacheConfigurations _redisCacheConfigurations;
        private OAuthSettingOption _oAuthSettingOption;
        private DispatcherOptions _dispatcherOptions;
        private GeneralOptions _generalOptions;
        private SendSMSOptions _sendSMSOptions;
        private SendMailOptions _sendMailOptions;
        private SwaggerOption _swaggerOption;
        private DeploymentOption _deploymentOption;
        private ContradictionOption _contradictionOption;
        private CircuitBreakerConfigurations _circuitBreakerConfigurations;
        private readonly InfraAppSettingHandler _infraAppSettingHandler;
        private readonly IWebHostEnvironment _env;

        public InfraAppSettingsHandler(QueueConfiguration queueConfiguration,
             RedisConfigurations redisConfigurations,
            NodeControlUnitConfiguration nodeControlUnit,
            DbConnectionOptions dbConnectionOptions,
            InfraAppSettingHandler infraAppSettingHandler,
            JwtSettingOptions jwtSettingOptions,
            WsdlSettingOptions wsdlSettingOptions,
            MediatorsSettingOption mediatorsSettingOption,
            RedisCacheConfigurations redisCacheConfigurations,
            OAuthSettingOption oAuthSettingOption,
            DispatcherOptions dispatcherOptions,
            GeneralOptions generalOptions,
            SendSMSOptions sendSMSOptions,
            SendMailOptions sendMailOptions,
            SwaggerOption swaggerOption,
            DeploymentOption deploymentOption,
            ContradictionOption contradictionOption,
            CircuitBreakerConfigurations circuitBreakerConfigurations,
            IWebHostEnvironment env)
        {
            _queueConfiguration = queueConfiguration;
            _redisConfigurations = redisConfigurations;
            _nodeControlUnitConfiguration = nodeControlUnit;
            _dbConnectionOptions = dbConnectionOptions;
            _infraAppSettingHandler = infraAppSettingHandler;
            _jwtSettingOptions = jwtSettingOptions;
            _wsdlSettingOptions = wsdlSettingOptions;
            _mediatorsSettingOption = mediatorsSettingOption;
            _redisCacheConfigurations = redisCacheConfigurations;
            _oAuthSettingOption = oAuthSettingOption;
            _dispatcherOptions = dispatcherOptions;
            _generalOptions = generalOptions;
            _sendSMSOptions = sendSMSOptions;
            _sendMailOptions = sendMailOptions;
            _swaggerOption = swaggerOption;
            _deploymentOption = deploymentOption;
            _contradictionOption = contradictionOption;
            _circuitBreakerConfigurations = circuitBreakerConfigurations;
            _env = env;
        }


        public void Update(string appVersion, string ip)
		{
            //var appSettings = _infraAppSettingHandler.GetInfraAppSettings(ApiGateway.Core.Business.Constants.DashboardApi, appVersion, ip, _env.IsDevelopment());

            //_queueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
            //_dbConnectionOptions.Set(JsonConvert.DeserializeObject<DbConnectionOptions>(appSettings.SelectToken("DbConnections").ToJsonWithSafeTime()));
            //_redisConfigurations.Set(JsonConvert.DeserializeObject<RedisConfigurations>(appSettings.SelectToken("RedisConfigurations").ToJsonWithSafeTime()));
            //_redisCacheConfigurations.Set(JsonConvert.DeserializeObject<RedisCacheConfigurations>(appSettings.SelectToken("RedisCacheConfigurations").ToJsonWithSafeTime()));
            //_nodeControlUnitConfiguration.Set(JsonConvert.DeserializeObject<NodeControlUnitConfiguration>(appSettings.SelectToken("NodeControlUnit").ToJsonWithSafeTime()));
            //_jwtSettingOptions.Set(JsonConvert.DeserializeObject<JwtSettingOptions>(appSettings.SelectToken("JwtSettingOptions").ToJsonWithSafeTime()));
            //_wsdlSettingOptions.Set(JsonConvert.DeserializeObject<WsdlSettingOptions>(appSettings.SelectToken("WsdlSettingOptions").ToJsonWithSafeTime()));
            //_mediatorsSettingOption.Set(JsonConvert.DeserializeObject<MediatorsSettingOption>(appSettings.SelectToken("MediatorsSettingOption").ToJsonWithSafeTime()));
            //_oAuthSettingOption.Set(JsonConvert.DeserializeObject<OAuthSettingOption>(appSettings.SelectToken("OAuthSettingOption").ToJsonWithSafeTime()));
            //_dispatcherOptions.Set(JsonConvert.DeserializeObject<DispatcherOptions>(appSettings.SelectToken("DispatcherOptions").ToJsonWithSafeTime()));
            //_generalOptions.Set(JsonConvert.DeserializeObject<GeneralOptions>(appSettings.SelectToken("GeneralOptions").ToJsonWithSafeTime()));
            //_sendSMSOptions.Set(JsonConvert.DeserializeObject<SendSMSOptions>(appSettings.SelectToken("SendSMSOptions").ToJsonWithSafeTime()));
            //_sendMailOptions.Set(JsonConvert.DeserializeObject<SendMailOptions>(appSettings.SelectToken("SendMailOptions").ToJsonWithSafeTime()));
            //_swaggerOption.Set(JsonConvert.DeserializeObject<SwaggerOption>(appSettings.SelectToken("SwaggerOption").ToJsonWithSafeTime()));
            //_deploymentOption.Set(JsonConvert.DeserializeObject<DeploymentOption>(appSettings.SelectToken("DeploymentOption").ToJsonWithSafeTime()));
            //_contradictionOption.Set(JsonConvert.DeserializeObject<ContradictionOption>(appSettings.SelectToken("ContradictionOption").ToJsonWithSafeTime()));
            //_circuitBreakerConfigurations.Set(JsonConvert.DeserializeObject<CircuitBreakerConfigurations>(appSettings.SelectToken("CircuitBreakerConfigurations").ToJsonWithSafeTime()));
            //_circuitBreakerConfigurations.FailureHttpStatusCodes = CircuitBreakerFailureHttpStatusCodeExtractor.Extract(_circuitBreakerConfigurations.FailureHttpStatusCodesStr);

        }
	}
}
