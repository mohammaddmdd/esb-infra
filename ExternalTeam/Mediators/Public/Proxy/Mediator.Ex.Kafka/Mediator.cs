using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Linq;
using System.Collections.Generic;
using Mediator.Proxy.Kafka.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Proxy.Kafka
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bodyBytes = dispatcherMessage.GetExtraValue<byte[]>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (bodyBytes == null || !bodyBytes.Any())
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

                var kafkaHeaders = new Dictionary<string, string>();
                var requiredHeaders = dispatcherMessage.ApiOptions["Ex-RequiredHeaders"].SplitString(",");

                HeadersHelper.AddHeaders(headers, kafkaHeaders, requiredHeaders);
                HeadersHelper.AddHeaders(dispatcherMessage, kafkaHeaders, requiredHeaders);
                HeadersHelper.AddHeader(kafkaHeaders, "RequestGUID", dispatcherMessage.RequestId);
                HeadersHelper.AddHeader(kafkaHeaders, "OriginalApiKey", dispatcherMessage.Client.ApiKey);

                dispatcherMessage.IsSyncQueueRequest = dispatcherMessage.StaticValues["Ex-Kafka-IsSyncQueueRequest"].ToSafeBool();

                dispatcherMessage.RequestMode = ProxyReqKind.KafkaRequest;

                dispatcherMessage.KafkaRequest = KafkaRequestModel.Create
                    (
                        KafkaRequestBody.Create(
                                kafkaHeaders,
                                bodyBytes.ConvertToString().JsonDeserialize<object>(),
                                dispatcherMessage.StaticValues["Ex-Kafka-ProducerCode"],
                                dispatcherMessage.StaticValues["Ex-Kafka-Version"].ToSafeDecimal(),
                                dispatcherMessage.StaticValues["Ex-Kafka-EventUid"],
                                DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                            ),
                        dispatcherMessage.StaticValues["Ex-Kafka-TopicName"],
                        dispatcherMessage.StaticValues["Ex-Kafka-BootstrapServer"],
                        dispatcherMessage.StaticValues["Ex-Kafka-Username"],
                        dispatcherMessage.StaticValues["Ex-Kafka-Password"],
                        dispatcherMessage.Client.Id.ToString()
                    );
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
            try
            {
                var hasResponseExtra = dispatcherMessage.StaticValues.TryGetValue("Ex-Kafka-ResponseExtraName", out var extraName);
                if (hasResponseExtra && !string.IsNullOrWhiteSpace(extraName))
                    dispatcherMessage.EndPointResponse = dispatcherMessage.GetExtraValue<string>(extraName);
                else
                {
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(dispatcherMessage.StaticValues["Ex-ProxyKafka-MediatorName"], StringComparison.OrdinalIgnoreCase));
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
