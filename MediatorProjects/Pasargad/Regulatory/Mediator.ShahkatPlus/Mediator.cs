
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.ShahkatPlus

{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            //dispatcherMessage.EndPointModel.MethodName += "?username=pasargad_gsb&password=Pasargad%40gsb543";
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            string authUsername = mediatorOptions["ShahkarAuthUsername"];
            string authPassword = mediatorOptions["ShahkarAuthPassword"];
            string username = mediatorOptions["ShahkarUsername"];
            string password = mediatorOptions["ShahkarPassword"];
            string shahkarProviderCode = mediatorOptions["ShahkarProviderCode"];
            var auth = $"{authUsername}:{authPassword}";
            var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));
            dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });

            var request = await dispatcherMessage.DeserializeBody<ShahkarRequest>();
            request.RequestId = $"{shahkarProviderCode}{DateTime.Now:yyyyMMddHHmmssffffff}";
            logger.MediatorInFlowData($@"requestId: {request.RequestId}");
            dispatcherMessage.EndPointModel.QueryStrings.Add("username", username);
            dispatcherMessage.EndPointModel.QueryStrings.Add("password", password);
            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request.ToJson());
        }
    }
}