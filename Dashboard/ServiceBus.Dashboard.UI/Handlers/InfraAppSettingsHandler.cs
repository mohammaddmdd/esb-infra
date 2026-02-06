using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Text;

namespace ServiceBus.Dashboard.UI.Handlers
{
    public class InfraAppSettingsHandler : IAppSettingHandler
    {
        private QueueConfiguration _queueConfiguration;
        private NodeControlUnitConfiguration _nodeControlUnit;
        private readonly InfraAppSettingHandler _infraAppSettingHandler;
        private readonly IWebHostEnvironment _env;

        public InfraAppSettingsHandler(QueueConfiguration queueConfiguration,
             NodeControlUnitConfiguration nodeControlUnit,
             InfraAppSettingHandler infraAppSettingHandler,
             IWebHostEnvironment env)
        {
            _queueConfiguration = queueConfiguration;
            _nodeControlUnit = nodeControlUnit;
            _infraAppSettingHandler = infraAppSettingHandler;
            _env = env;
        }


        public void Update(string appVersion, string ip)
        {
            //var appSettings = _infraAppSettingHandler.GetInfraAppSettings(Constants.ESB, appVersion, ip, _env.IsDevelopment());
            //_queueConfiguration.Set(JsonConvert.DeserializeObject<QueueConfiguration>(appSettings.SelectToken("QueueConfiguration").ToJsonWithSafeTime()));
            //_nodeControlUnit.Set(JsonConvert.DeserializeObject<NodeControlUnitConfiguration>(appSettings.SelectToken("NodeControlUnit").ToJsonWithSafeTime()));
            //var _configuration = new ConfigurationBuilder()
            //    .AddJsonStream(new MemoryStream(Encoding.ASCII.GetBytes(appSettings.ToJson()))).Build();
            //SystemSettings.UpdateSettings(_configuration);
        }
    }
}
