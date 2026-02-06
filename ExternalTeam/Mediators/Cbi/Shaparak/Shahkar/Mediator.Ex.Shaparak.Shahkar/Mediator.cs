using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using HeaderHelper = Mediator.Ex.Shaparak.Shahkar.Helper.HeaderHelper;
using Mediator.Ex.Shaparak.Shahkar.Models;

namespace Mediator.Ex.Shaparak.Shahkar
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var extra = dispatcherMessage.GetExtraValue<string>("ShahkarRequest");
            var inputRequest = string.IsNullOrWhiteSpace(extra) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    extra.JsonDeserialize<InputRequest>();

            var auth = $"{dispatcherMessage.ApiOptions["HubShahkarUsername"]}:{dispatcherMessage.ApiOptions["HubShahkarPassword"]}";
            HeaderHelper.AddAuthHeader(dispatcherMessage, auth);

            var requestId = $"{dispatcherMessage.ApiOptions["HubShahkarProviderCode"]}{DateTime.Now:yyyyMMddHHmmssffffff}";
            var outputRequest = OutputRequest.Set(inputRequest, requestId);
            
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.SetExtraValue("ShahkarResponse", dispatcherMessage.EndPointResponse);
        }
    }
}
