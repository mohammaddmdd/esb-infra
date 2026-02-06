using Apache.NMS;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using Spring.Messaging.Nms.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Models
{
    public class EsbAsyncRequestListener : IMessageListener
    {
        private readonly ILogger<EsbAsyncRequestListener> _logger;
        private EsbRequestDelegate requestDelegate;
        private ConcurrentDictionary<string, object> incomingRequests = new ConcurrentDictionary<string, object>();
        private readonly IApiCircuitBreakerProtectorFactory _apiCircuitBreakerProtectorFactory;
        private readonly NodeControlManager nodeControlManager;

        public EsbAsyncRequestListener(ILogger<EsbAsyncRequestListener> logger, IAppBuilder appBuilder, IApiCircuitBreakerProtectorFactory apiCircuitBreakerProtectorFactory, NodeControlManager nodeControlManager)
        {
            _logger = logger;
            requestDelegate = appBuilder.RequestDelegate;
            _apiCircuitBreakerProtectorFactory = apiCircuitBreakerProtectorFactory;
            this.nodeControlManager = nodeControlManager;
        }

        public void OnMessage(IMessage message)
        {
            try
            {

                if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                {
                    _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                    message.Acknowledge();
                    return;
                }
                _logger.LogWarning($"Message Recived: {message.NMSCorrelationID}");
                Stopwatch watcher = new Stopwatch();
                watcher.Start();
                while (incomingRequests.Count >= SystemSettings.QueueConfiguration.MaxIncomingRequestCount)
                {
                    if (!((Apache.NMS.ActiveMQ.Commands.ActiveMQMessage)message).Connection.IsStarted)
                    {
                        incomingRequests.Clear();
                        _logger.LogDebug($"QConnectionStoped. Qname: {message.NMSDestination.ToSafeString().Split('/').Last()}. Elapsed: {watcher.ElapsedMilliseconds}.");
                        return;
                    }

                    Thread.Sleep(SystemSettings.QueueConfiguration.MaxIncomingRequestCheckingInterval);
                    _logger.LogWarning($"QIncomeDelay: {message.NMSDestination.ToSafeString().Split('/').Last()}, {watcher.ElapsedMilliseconds}.");
                }
                _logger.LogWarning($"Message Recived. ActiveCount: {incomingRequests.Count}, Q: {message.NMSDestination.ToSafeString().Split('/').Last()}, Delay: {watcher.ElapsedMilliseconds}, MsgTStamp: {message.NMSTimestamp.ToSafeString()}. ");

                string qName = message.NMSDestination.ToString();

                watcher.Stop();
                var task =
                incomingRequests.TryAdd(message.NMSCorrelationID, null);
                if (nodeControlManager.IsProcessingLocked())
                {
                    _logger.LogInformation($"EsbAsyncRequestListener qName:{qName} - Locked");
                }
                else
                {
                    nodeControlManager.IncreaseRequestCount(qName);
                    Task.Run(async () =>
                    {
                        message.Acknowledge();
                        await RequestProcess(message);
                        incomingRequests.TryRemove(message.NMSCorrelationID, out var _);
                        nodeControlManager.DecreaseRequestCount(qName);
                    }).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"EsbAsyncRequestListener OnMessage Error- {ex.Message}");
            }

        }

        #region PrivateMethods

        private async Task RequestProcess(IMessage message)
        {
            ITextMessage textMessage = null;
            try
            {

                var reqId = message.Properties["RequestId"].ToString();

                using (LogContext.PushProperty(Core.Business.Constants.RequestId, $"{reqId}_AsyncListener"))
                {
                    _logger.LogInformation($@" Read IText");

                    textMessage = message as ITextMessage;

                    if (textMessage != null)
                    {
                        var requestContextMessageModel = textMessage.Text.JsonDeserialize<QueueRequestMessageModel>();
                        var context = RequestContextFactory.CreateContextFromQueue(requestContextMessageModel);
                        var requestResponse = requestContextMessageModel.Headers.FirstOrDefault(h => h.Key == "RequestResponse");
                        if (!string.IsNullOrEmpty(requestResponse.Value))
                        {
                            var requestResponseModel = requestResponse.Value.JsonDeserialize<RequestResponseModel>();
                            //requestResponseModel.AsyncPattern = requestResponseModel.RequestId.EncryptText(SystemSettings.RequestManagerOptions.EsbSymmetricKey);
                            requestResponseModel.IsRequestAsync = false;
                            context.Request.Body = requestResponseModel.RequestBodyBytes;
                            await _apiCircuitBreakerProtectorFactory.CreateApiCircuitBreakerProtector().Protect(requestResponseModel.Module);
                            context.RequestResponse = requestResponseModel;
                        }

                        CalculateHeaders(context);
                        //using (LogContext.PushProperty("ReqId", context.Request.Headers.GetValue("RequestGUID").FirstOrDefault()))
                        //using (LogContext.Push(new InProcessRequestIdEnricher(context)))
                        //{
                        await requestDelegate(context);
                        //}
                    }
                    else
                        _logger.LogWarning(@"TextMessage empty");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $@"Cid: {message.NMSCorrelationID}, ErrorMsg: {textMessage}, {exception.Message}, Msg: {textMessage.ToSafeJson()}.");
            }
        }

        private static Dictionary<string, string[]> CalculateHeaders(RequestContext requestContext)
        {
            requestContext.Request.Headers.Remove("AsyncRequest");
            requestContext.Request.Headers.Remove("AsyncInquiry");

            return new Dictionary<string, string[]>
            {
                {"AsyncRequestSpecialToken", new[] {SystemSettings.RequestManagerOptions.EsbSymmetricKey}},
            };
        }

        #endregion

    }
}
