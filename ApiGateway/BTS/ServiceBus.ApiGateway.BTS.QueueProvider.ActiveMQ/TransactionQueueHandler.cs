using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services.Commands.Queue;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using SharedLibrary_Temp;
using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTS.QueueProvider.ActiveMQ
{
    public class TransactionQueueHandler : ITransactionQueueHandler
    {
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly QueueConfiguration _queueConfig;

        public TransactionQueueHandler(
            IActiveMqHandler activeMqHandler,
            QueueConfiguration queueConfig)
        {
            _activeMqHandler = activeMqHandler;
            _queueConfig = queueConfig;
        }

        public async Task<BtmReverseResponse> SendingToQueueWaitForResponse(TransactionToReverse transaction)
        {
            var message = new ServiceBus.QueueProvider.Models.ActiveMqProxyMessage
            {
                RequestId = transaction.RequestId,
                MessageBody = transaction.MessageBody.ToJson(), 
                ExtraData = transaction.Token,
                BtsCall = transaction.MessageBody.BtSCall
            };
            var messageProxy = ServiceBus.QueueProvider.Models.ActiveMqSendProxyMessage.Create(
                message,
                QueueExecutorZoneManager.Get(ActiveMqQueueName.Reversetransactions),
                TimeSpan.FromMilliseconds(_queueConfig.TimeToLiveMilliSec));


            var responseMessage = await _activeMqHandler.SendingToQueueWaitForResponse(messageProxy);

            return responseMessage.Content.JsonDeserialize<BtmReverseResponse>();
        }
    }
}
