using Apache.NMS;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using System.Collections.Concurrent;
using System.Diagnostics;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners
{
    public abstract class ListenerWithAcknowlegConfig<TListener, TMessageToHandle> : IMessageListener<TListener> where TMessageToHandle : IMessageToHandle
    {
        #region properties & constructors
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TListener> _logger;
		private bool _sendAckBeforeProcess;
		private int _maxIncomingRequestCount;
		private int _maxIncomingRequestCheckingInterval;
        private readonly NodeControlManager nodeControlManager;
        private string _listenerName;
        public string ExQName = ActiveMqQueueName.BtmException.ToString(); 

        private ConcurrentDictionary<string, string> incomingRequests = new ConcurrentDictionary<string, string>();

        public ListenerWithAcknowlegConfig(ILogger<TListener> logger, bool sendAckBeforeProcess,
            string listenerName, IServiceProvider serviceProvider, int maxIncomingRequestCount,
            int maxIncomingRequestCheckingInterval,
            NodeControlManager nodeControlManager)
        {
            _logger = logger;
            _sendAckBeforeProcess = sendAckBeforeProcess;
            _listenerName = listenerName;
            _serviceProvider = serviceProvider;
            _maxIncomingRequestCount = maxIncomingRequestCount;
            _maxIncomingRequestCheckingInterval = maxIncomingRequestCheckingInterval;
            this.nodeControlManager = nodeControlManager;
        }

        #endregion

        public void OnMessage(IMessage message)
        {
            try
            {
				var correlationId = message.NMSCorrelationID;
                if (string.IsNullOrEmpty(correlationId) && message.Properties.Contains("Correlation_ID"))
                    correlationId = message.Properties.GetString("Correlation_ID");

                string qName = message.NMSDestination.ToString();

                if (string.IsNullOrEmpty(correlationId) && message.Properties.Contains("RequestId"))
                {
					correlationId = message.Properties.GetString("RequestId");
					
                }
                if (string.IsNullOrEmpty(correlationId))
                {
                    nodeControlManager.DecreaseRequestCount(qName);
                    _logger.LogError($"message with no corelationId or requestId recieved. message : {message}");
                    return;
                }

				_logger.LogDebug($"Message Recived: {correlationId}. Q: {((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)message.NMSDestination).QueueName} ");

                if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                {
                    nodeControlManager.DecreaseRequestCount(qName);
                    _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId/ReqId:{correlationId}");
                    message.Acknowledge();
                    return;
                }

                Stopwatch watcher = new Stopwatch();
                watcher.Start();
                while (incomingRequests.Count() >= _maxIncomingRequestCount)
                {
                    Thread.Sleep(_maxIncomingRequestCheckingInterval);
                    _logger.LogWarning($"QIncomeDelay:{correlationId}, {_listenerName}, {watcher.ElapsedMilliseconds}.");
                }
                _logger.LogDebug($"Message Recived. ActiveCount: {incomingRequests.Count()}, Q: {((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)message.NMSDestination).QueueName}, Delay: {watcher.ElapsedMilliseconds}, MsgTStamp: {message.NMSTimestamp.ToSafeString()}. RequestId: {message.Properties.GetString("RequestId")}");

                watcher.Stop();
                incomingRequests.TryAdd(correlationId, _listenerName);


                Task.Run(async () => {
                    await ProcessMessageAsync(message);
                    nodeControlManager.DecreaseRequestCount(message.NMSDestination.ToString());
                    incomingRequests.TryRemove(correlationId, out var _);
                    _logger.LogDebug(@$"MsgCompelete: {message.NMSDestination}, CId/ReqId:{correlationId}");
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{_listenerName} OnMsg Err- {ex.Message}");
            }
        }

        private async Task ProcessMessageAsync(IMessage message)
        {
            if (_sendAckBeforeProcess)
                message.Acknowledge();

            try
            {
                var textMessage = message as ITextMessage;
                if (textMessage == null)
                {
                    _logger.LogError($"{_listenerName} - recived msg is not of type ITextMessage. msg: {message}");
                    return;
                }

				var correlationId = textMessage.NMSCorrelationID?.ToString() ?? message.Properties.GetString("Correlation_ID");
				
                var requestId = string.IsNullOrEmpty(correlationId) ? (string)textMessage.Properties["RequestId"] : correlationId;

                var retryCount = textMessage.Properties["RetryCount"] != null ? Convert.ToInt32(textMessage.Properties["RetryCount"]) : 0;

                using (LogContext.PushProperty("JobId", $"{requestId}_{_listenerName}"))
                {
                    try
                    {
                        var messageToHandle = textMessage.Text.JsonDeserialize<TMessageToHandle>();
                        using (var scope = _serviceProvider.CreateScope())
                        {
                            var handler = scope.ServiceProvider.GetRequiredService<IScopeLifeCycleMessageHandler<TMessageToHandle>>();
                            await handler.HandleAsync(messageToHandle, retryCount, ExQName);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $@"Cid/reqId: {correlationId} - Msg: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $@"Cid: {message.NMSCorrelationID} - Msg: {ex.Message}");

            }


            if (!_sendAckBeforeProcess)
                message.Acknowledge();

        }
    }
}
