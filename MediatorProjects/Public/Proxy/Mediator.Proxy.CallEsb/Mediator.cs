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

namespace Mediator.Proxy.CallEsb
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var apiKey = dispatcherMessage.GetExtraValue<string>("EsbApiKey");
                apiKey = string.IsNullOrEmpty(apiKey)
                    ? SystemSettings.RequestManagerOptions.MediatorOptions["EsbProxyApiKey"]
                    : apiKey;

                var headers = await requestManager.EsbSignRequest(
                    new Uri(dispatcherMessage.GetEndPoint()),
                    dispatcherMessage.BodyBytes,
                    apiKey
                );
               
                foreach (var header in headers.Where(x=>x.Key.ToLower() != "accept-version"))
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey(header.Key))
                        dispatcherMessage.RequestHeaders.Add(header.Key, header.Value);
                    else
                        dispatcherMessage.RequestHeaders[header.Key] = header.Value;
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("RequestGUID"))
                    dispatcherMessage.RequestHeaders.Add("RequestGUID",new[]{ dispatcherMessage.RequestId });
                else
                    dispatcherMessage.RequestHeaders["RequestGUID"] = new[]{ dispatcherMessage.RequestId };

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
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.Count;
        }
    }
}
