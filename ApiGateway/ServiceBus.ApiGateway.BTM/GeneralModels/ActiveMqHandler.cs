using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.InterFace;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Models;
using System;
using System.Threading.Tasks;
using Serilog.Context;

namespace ServiceBus.ApiGateway.BTM.GeneralModels
{
    public class ActiveMqHandler : IActiveMqHandler
    {
        private readonly ILogger<ActiveMqHandler> _logger;
        private readonly QueueConfiguration _queueConfig;
        private readonly IActiveMQInternalHandler _activeMqInternalHandler;

        public ActiveMqHandler(ILogger<ActiveMqHandler> logger, QueueConfiguration queueConfig, IActiveMQInternalHandler activeMqInternalHandler)
        {
            _logger = logger;
            _queueConfig = queueConfig;
            _activeMqInternalHandler = activeMqInternalHandler;
        }
        public async Task<ResponseMessage> SendingToQueueWaitForResponse(IQueueSendProxyMessage model)
        {
            ResponseMessage responseMessage = null;
            model.QueueMessage.RequestId = string.IsNullOrEmpty(model.QueueMessage.RequestId)
                ? Guid.NewGuid().ToString().Replace("-", "")
                : model.QueueMessage.RequestId;

            using (LogContext.PushProperty("JobId", $"{model.QueueMessage.RequestId}"))
            {
                try
                {
                    var queue = await _activeMqInternalHandler.SendToQueueSync(model);
                    responseMessage = !string.IsNullOrWhiteSpace(queue.Response) ? queue.Response.JsonDeserialize<ResponseMessage>() : null;

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception SendingToQueueWaitForResponse Message: " + ex.Message);
                }
            }
            return responseMessage;
        }
        public IQueueSendProxyMessage CreateActiveMqProxyMessage(string reqId, ActiveMqQueueName queueName, string model)
        {
            var message = new ActiveMqProxyMessage
            {
                RequestId = string.IsNullOrEmpty(reqId) ? Guid.NewGuid().ToString().Replace("-", "") : reqId,
                MessageBody = model,
                DataKind = (int)TransactionKind.HttpRequest,
                DataKindName = TransactionKind.HttpRequest.ToString()
            };
            return ActiveMqSendProxyMessage.Create(message, queueName, TimeSpan.FromMilliseconds(_queueConfig.TimeToLiveMilliSec));
        }

        public async Task<bool> RetrySendingToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "", long delay = 0)
        {
            var queueResult = false;
            using (LogContext.PushProperty("JobId", $"{reqId}"))
            {
                try
                {
                    queueResult = await _activeMqInternalHandler.RetrySendToQueue(message, queueName, reqId, delay);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Exception SendingToQueue Message:{ex.Message}", ex);
                }
            }
            return queueResult;
        }

        public async Task<bool> SendingToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "")
        {
            var queueResult = false;
            try
            {
                queueResult = await _activeMqInternalHandler.SendToQueue(message, queueName, reqId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"RId : {reqId} -- Exception SendingToQueue Message:{ex.Message}", ex);
            }
            return queueResult;
        }
    }
}
