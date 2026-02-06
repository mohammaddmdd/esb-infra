using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public class BatchTransactionHandlerWithSyncReplyDecorator : IBatchTransactionHandler
    {
        #region properties & constructors
        private readonly IActiveMqDynamicHandler _activeMqHandler;
        private readonly IBatchTransactionHandler _batchTransactionHandler;

        public BatchTransactionHandlerWithSyncReplyDecorator(IActiveMqDynamicHandler activeMqHandler,
            IBatchTransactionHandler batchTransactionHandler)
        {
            _activeMqHandler = activeMqHandler;
            _batchTransactionHandler = batchTransactionHandler;
        }
        #endregion

        public async Task HandleAsync(BatchTransaction batchTransaction, int retryCount = 0)
        {
            await _batchTransactionHandler.HandleAsync(batchTransaction, retryCount);
            if(batchTransaction.IsProcessCompleted)
                await SendReply(batchTransaction);
        }

        #region private methods
        private async Task SendReply(BatchTransaction batchTransaction)
        {
            var model = new QueueReplyMessage
            {
                ReplyMessage = "IsCompleted:true",
                RequestId = batchTransaction.RequestId,
                NMSCorrelationID = batchTransaction.NMSCorrelationID,
                NMSReplyTo = GetDestinationReply(GetQueueNameByRefNumber(batchTransaction.NMSCorrelationID)),
            };

			_ = await _activeMqHandler.ReplyToQueue(model);
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();
        }

        private IDestination GetDestinationReply(string queueName)
        {
            if (!_activeMqHandler.MessageDestinations.TryGetValue(queueName, out var destination))
                return _activeMqHandler.CreateDestination(queueName);

            return destination;
        }
        #endregion
    }
}
