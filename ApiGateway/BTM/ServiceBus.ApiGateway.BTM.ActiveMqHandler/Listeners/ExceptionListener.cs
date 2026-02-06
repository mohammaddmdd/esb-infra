//using System;
//using Apache.NMS;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using Serilog.Context;
//using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
//using ServiceBus.ApiGateway.Core.Business.Models;

//namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners
//{
//    public abstract class ExceptionListener<T> : IMessageListener<T>
//    {
//        #region properties & constructors
//        private readonly ILogger<T> _logger;
//        private readonly IActiveMqHandler _activeMqHandler;
//        private readonly QueueExecutorZone _destinationQueueName;
//        private readonly QueueExecutorZone _exceptionPoolQueueName;
//        public ExceptionListener(ILogger<T> logger, IActiveMqHandler activeMqHandler,
//            QueueExecutorZone destinationQueueName, QueueExecutorZone exceptionPoolQueueName)
//        {
//            _logger = logger;
//            _activeMqHandler = activeMqHandler;
//            _destinationQueueName = destinationQueueName;
//            _exceptionPoolQueueName = exceptionPoolQueueName;
//        }
//        #endregion

//        public void OnMessage(IMessage message)
//        {

//            if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
//            {
//                message.Acknowledge();
//                _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
//                return;
//            }

//            var textMessage = message as ITextMessage;
//            try
//            {
//                (bool validMessage, SmallQueueMessage queueMessage) = BuildMessage(textMessage, _destinationQueueName);
//                if (!validMessage)
//                    message.Acknowledge();

//                    using (LogContext.PushProperty("JobId", $"{queueMessage.RequestId}_{_destinationQueueName}-ExpListener"))
//                    {
//                        _logger.LogInformation($@"RC:{queueMessage.RetryCount} send TrxQ");

//                        if (_activeMqHandler.SendToQueue(queueMessage).Result)
//                            message.Acknowledge();
//                        else
//                            _logger.LogWarning($@"RC:{queueMessage.RetryCount} - Cid:{message.NMSCorrelationID} NoAck Failed Send TrxQ msg:{message.ToSafeJson()}");
//                    }
//            }

//            catch (Exception ex)
//            {
//                (bool validMessage, SmallQueueMessage queueMessage) = BuildMessage(textMessage, _exceptionPoolQueueName);
//                _logger.LogError(ex, $@"RId-{queueMessage?.RequestId} -" + ex.Message);
//                if (_activeMqHandler.SendToQueue(queueMessage).Result)
//                    message.Acknowledge();
//            }
//        }

//        private (bool validMessage, SmallQueueMessage queuMessage) BuildMessage(ITextMessage textMessage, QueueExecutorZone queueName)
//        {
//            if (textMessage?.Properties == null || textMessage.Properties.Count == 0)
//                return (false, null);


//            return (false, new SmallQueueMessage
//            {
//                CoRelationId = textMessage.NMSCorrelationID,
//                MessageBody = textMessage.Text,
//                MsgPriority = textMessage.NMSPriority,
//                QueueName = queueName.QueueName,
//                TimeOut = textMessage.NMSTimeToLive,
//                TimeToLive = textMessage.NMSTimeToLive,
//                RequestId = textMessage.Properties["RequestId"]?.ToString() ?? "",
//                ClientId = textMessage.Properties["RetryCount"] != null ? Convert.ToInt32(textMessage.Properties["RetryCount"]) : 0,
//                RetryCount = textMessage.Properties["RetryCount"] != null ? Convert.ToInt32(textMessage.Properties["RetryCount"]) : 0
//            });
//        }
//    }
//}
