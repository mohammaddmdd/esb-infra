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
using ServiceBus.ApiGateway.Core.Business.Enums;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Mediator.Proxy.QueueCallEsb.Models;

namespace Mediator.Proxy.QueueCallEsb
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bodyBytes = dispatcherMessage.GetExtraValue<byte[]>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (bodyBytes == null)
                    bodyBytes = dispatcherMessage.BodyBytes;

                var apiKey = dispatcherMessage.GetExtraValue<string>("EsbApiKey");

                apiKey = string.IsNullOrEmpty(apiKey)
                    ? dispatcherMessage.ApiOptions["EsbProxyApiKey"]
                    : apiKey;

                var headers = await requestManager.EsbSignRequest(
                    new Uri(dispatcherMessage.GetEndPoint()),
                    bodyBytes,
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

                var route = new Uri(dispatcherMessage.GetEndPoint());

                var requestHeaders = new Dictionary<string, string>();
                foreach (var requestHeader in dispatcherMessage.RequestHeaders)
                {
                    requestHeaders.Add(requestHeader.Key, requestHeader.Value.FirstOrDefault());
                }

                var outputRequest = OutputRequest.Set(dispatcherMessage, route.AbsolutePath, requestHeaders, bodyBytes);

                dispatcherMessage.IsSyncQueueRequest = dispatcherMessage.StaticValues["Ex-QueueCallEsb-IsSync"].ToSafeBool();
                dispatcherMessage.RequestMode = ProxyReqKind.QueueRequest;

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: dispatcherMessage.StaticValues["Ex-QueueCallEsb-ConnectionName"],
                    connectionUriString: dispatcherMessage.StaticValues["Ex-QueueCallEsb-ConnectionUri"],
                    content: outputRequest.ToJson(),
                    writeQueue: dispatcherMessage.StaticValues["Ex-QueueCallEsb-QueueNameIn"],
                    readQueue: dispatcherMessage.StaticValues["Ex-QueueCallEsb-QueueNameOut"],
                    isAsync: !dispatcherMessage.IsSyncQueueRequest,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    consumerListenerIsActive: true,
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                    username: dispatcherMessage.StaticValues["Ex-QueueCallEsb-EsbActiveMqUserName"],
                    password: dispatcherMessage.StaticValues["Ex-QueueCallEsb-EsbActiveMqPassword"]
                 );
                logger.MediatorInFlowData($"ConnectionName:{ dispatcherMessage.QueueRequest.ConnectionName}_ConnectionUri:{ dispatcherMessage.QueueRequest.ConnectionUriString}");
                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>( ActiveMqPropertyType.String, "RequestId",dispatcherMessage.RequestId)
                };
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
            try
            {
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(dispatcherMessage.StaticValues["Ex-QueueCallEsb-MediatorName"], StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }
    }
}