using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Hrm.Wrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var Request = dispatcherMessage.RequestResponse.RequestUrl.Split('/').LastOrDefault();
            dispatcherMessage.EndPointModel.EndPointUri += "/" + Request;

            var token = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.StaticValues.GetValue("ErpTokenName"));
            if (string.IsNullOrEmpty(token))
            {
                MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                logger.LogWarning("TokenNotSetInExtraValue");
                return;
            }
            else
                AddTokenToHeader(dispatcherMessage, token);

            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;


        }
        private void MoveToPrevMediatorToGetValidToken(IDispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Hrm.GetToken");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private void AddTokenToHeader(IDispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
            {
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
            }
        }

    }
}
