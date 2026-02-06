using System;
using Apache.NMS;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.InterFace;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Spring.Messaging.Nms.Core;
using System.Linq;
using Serilog.Context;

namespace ServiceBus.ApiGateway.BTM.GeneralModels
{
    public class TransactionExListener : IMessageListener
    {
        private readonly ILogger<TransactionExListener> _logger;
        private readonly Configs.Options _options;
        private string _requestId;
        private readonly IActiveMqHandler _activeMqHandler;
        public TransactionExListener(ILogger<TransactionExListener> logger, IOptions<Configs.Options> options, IActiveMqHandler activeMqHandler)
        {
            _logger = logger;
            _options = options.Value;
            _activeMqHandler = activeMqHandler;
        }

        public void OnMessage(IMessage message)
        {
            _requestId = string.Empty;
            var textMessage = message as ITextMessage;
            try
            {
                if (textMessage?.Properties != null && textMessage.Properties.Count > 0)
                {
                    _requestId = textMessage.Properties["RequestId"]?.ToString() ?? "";
                    using (LogContext.PushProperty("JobId", $"{_requestId}_TrxExListener"))
                    {
                        var retryCount = textMessage.Properties["RetryCount"] != null ? Convert.ToInt32(textMessage.Properties["RetryCount"]) : 0;

                        _logger.LogInformation($@"RC:{retryCount} send TrxQ");

                        if (_activeMqHandler.SendingToQueue(textMessage, ActiveMqQueueName.Transactions, _requestId).Result)
                            message.Acknowledge();
                        else
                            _logger.LogWarning($@"RC:{retryCount} - Cid:{message.NMSCorrelationID} NoAck Failed Send TrxQ msg:{message.ToSafeJson()}");
                    }
                }
                else
                    message.Acknowledge();
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, $@"RId-{_requestId} -" + ex.Message);
                if (_activeMqHandler.SendingToQueue(textMessage, ActiveMqQueueName.BtmExceptionPool, _requestId).Result)
                    message.Acknowledge();
            }
        }
    }
}
