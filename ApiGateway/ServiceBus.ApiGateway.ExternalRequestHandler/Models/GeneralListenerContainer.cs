using Apache.NMS;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Interfaces.RequestHandlers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using Spring.Messaging.Nms.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
	public interface IGeneralListenerContainer
    {
        void SetStackCounters(Dictionary<string, ConcurrentStack<bool>> counters);
        void OnMessage(IMessage message);
    }


    public class GeneralListenerContainer : IMessageListener, IGeneralListenerContainer
    {
        protected ILogger<GeneralListenerContainer> _logger;
        private readonly RRMConfiguration _rrmConfiguration;
        private readonly IncomingQFilter _incomingQFilter;
        private readonly QueueConfiguration _queueConfiguration;
        private readonly IRequestHandler _requestHandler;
        private readonly NodeControlManager nodeControlManager;
        Dictionary<string, ConcurrentStack<bool>> nodeRequestCounterQueues = new Dictionary<string, ConcurrentStack<bool>>();

        public GeneralListenerContainer(
            ILogger<GeneralListenerContainer> logger,
            RRMConfiguration rrmConfiguration,
            IncomingQFilter incomingQFilter,
            QueueConfiguration queueConfiguration,
            IRequestHandler requestHandler,
            NodeControlManager nodeControlManager)
        {
            _logger = logger;
            _rrmConfiguration = rrmConfiguration;
            _incomingQFilter = incomingQFilter;
            _queueConfiguration = queueConfiguration;
            _requestHandler = requestHandler;
            this.nodeControlManager = nodeControlManager;
        }

        private ConcurrentDictionary<string, string> incomingRequests = new ConcurrentDictionary<string, string>();

        public void SetStackCounters(Dictionary<string, ConcurrentStack<bool>> counters)
        {
            nodeRequestCounterQueues = counters;
        }

        public void OnMessage(IMessage message)
        {
            try
            {
				var queueName = message.NMSDestination.ToSafeString().Split('/').Last();
                _logger.LogInformation($"Message Recived: {message.NMSCorrelationID}. Q: {queueName}");

                if (nodeControlManager.IsProcessingLocked())
                {
                    _logger.LogDebug($"Node incomming IncommingQueue request is locked: {message.NMSCorrelationID}");
                }
                else
                {
                    if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                    {
                        _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                        message.Acknowledge();
                        return;
                    }

                    var option = _incomingQFilter.Queues?.Values.FirstOrDefault(a => a.QName == queueName);
                    var maxIncomingRequestCount = option?.MaxIncomingRequestCount ?? _rrmConfiguration.MaxIncomingRequestCount;
                    var maxIncomingRequestCheckingInterval = option?.MaxIncomingRequestCheckingInterval ?? _rrmConfiguration.MaxIncomingRequestCheckingInterval;

                    Stopwatch watcher = new Stopwatch();
                    watcher.Start();
                    while (incomingRequests.Where(s => s.Value == queueName).Count() >= maxIncomingRequestCount)
                    {
                        Thread.Sleep(maxIncomingRequestCheckingInterval);
                        _logger.LogWarning($"QIncomeDelay: {queueName}, {watcher.ElapsedMilliseconds}.");
                    }
                    _logger.LogInformation($"Message Recived. ActiveCount: {incomingRequests.Where(s => s.Value == queueName).Count()}, Q: {queueName}, Delay: {watcher.ElapsedMilliseconds}, MsgTStamp: {message.NMSTimestamp.ToSafeString()}. ");

                    watcher.Stop();

                    var sendAckBefore = (bool)_queueConfiguration.SendAckBeforeProcess;
                    if (message.Properties.Contains("SendAckBefore"))
                        sendAckBefore = (bool)message.Properties["SendAckBefore"];

                    incomingRequests.TryAdd(message.NMSCorrelationID, queueName);
                    nodeControlManager.IncreaseRequestCount(nodeRequestCounterQueues[queueName], queueName);
                    Task.Run(async () =>
                    {
                        if (sendAckBefore)
                            message.Acknowledge();

                        await RequestProcess(message);

                        if (!sendAckBefore)
                            message.Acknowledge();

                        incomingRequests.TryRemove(message.NMSCorrelationID, out var _);
                        nodeControlManager.DecreaseRequestCount(nodeRequestCounterQueues[queueName], queueName);
                    }).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GeneralListenerContainer Q: {message.NMSDestination.ToSafeString().Split('/').Last()} OnMessage Error- {ex.Message}");
            }
        }

        protected virtual async Task RequestProcess(IMessage message)
        {
			var reqId = string.Empty;
            ITextMessage textMessage = null;
            try
            {
                reqId = message.Properties["RequestId"].ToString();
                var waitForResponse = Convert.ToBoolean(message.Properties["WaitForResponse"].ToString());
                textMessage = message as ITextMessage;
                
                await _requestHandler.ProcessRequest(ExternalRequestModel.SetFromProxy(textMessage, reqId, waitForResponse));
            }
            catch (Exception exception)
            {
                using (LogContext.PushProperty("JobId", $"{reqId}"))
                {
                    _logger.LogError(exception, $@"Q:{message.NMSDestination.ToSafeString().Split('/').Last()} - Cid: {message.NMSCorrelationID} - ErrMsg: {textMessage} - {exception.Message} - Msg: {textMessage.ToSafeJson()}");
                    _logger.LogError(exception, "exception In Process Message");
                    _logger.LogError(exception.InnerException, "Inner exception In Process Message");
                }
            }
        }
    }
}
