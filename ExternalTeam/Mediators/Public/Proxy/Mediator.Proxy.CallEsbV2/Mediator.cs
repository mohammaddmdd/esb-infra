using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.Proxy.CallEsbV2
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var apiKey = dispatcherMessage.GetExtraValue<string>("EsbApiKey");
                apiKey = string.IsNullOrEmpty(apiKey)
                    ? dispatcherMessage.ApiOptions["EsbProxyApiKey"]
                    : apiKey;

                var headers = await requestManager.EsbSignRequest(
                    new Uri(dispatcherMessage.GetEndPoint()),
                    dispatcherMessage.BodyBytes,
                    apiKey
                );

                foreach (var header in headers.Where(x => x.Key.ToLower() != "accept-version"))
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey(header.Key))
                        dispatcherMessage.RequestHeaders.Add(header.Key, header.Value);
                    else
                        dispatcherMessage.RequestHeaders[header.Key] = header.Value;
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("RequestGUID"))
                    dispatcherMessage.RequestHeaders.Add("RequestGUID", new[] { dispatcherMessage.RequestId });
                else
                    dispatcherMessage.RequestHeaders["RequestGUID"] = new[] { dispatcherMessage.RequestId };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("OriginalApiKey"))
                    dispatcherMessage.RequestHeaders.Add("OriginalApiKey", new[] { dispatcherMessage.Client.ApiKey });
                else
                    dispatcherMessage.RequestHeaders["OriginalApiKey"] = new[] { dispatcherMessage.Client.ApiKey };

                dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.SetExtraValue("HttpStatusCode", dispatcherMessage.StatusCode.ToString());
            dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            var mediatorName = dispatcherMessage.ApiOptions.TryGetValue("Ex-CallEsbV2-MediatorName", out var value) ? value : dispatcherMessage.StaticValues["Ex-CallEsbV2-MediatorNameStatic"];

            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(mediatorName, StringComparison.OrdinalIgnoreCase));


        }
    }
}
