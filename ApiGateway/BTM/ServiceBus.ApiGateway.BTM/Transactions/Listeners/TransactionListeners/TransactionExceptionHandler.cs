using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTMExceptionPool = BTM.Domain.Transactions.BtmExceptionPool;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public interface ITransactionExceptionHandler
    {
        Task ReQueueFailedProccessAsync(BatchTransaction batchTransaction, int transactionIndexCuasedException, string exQname);
    }

    public class TransactionExceptionHandler : ITransactionExceptionHandler
    {
        #region properties & constructors
        private readonly ILogger<TransactionExceptionHandler> _logger;
        private readonly Configs.Options _options;
        private readonly IActiveMqHandler _activeMqHandler;

        public TransactionExceptionHandler(
            ILogger<TransactionExceptionHandler> logger,
            Configs.Options options,
            IActiveMqHandler activeMqHandler)
        {
            _logger = logger;
            _options = options;
            _activeMqHandler = activeMqHandler;
        }
        #endregion

        public async Task ReQueueFailedProccessAsync(BatchTransaction oldBatchTransaction, int transactionIndexCuasedException, string exQname)
        {
            var batchTransaction = BuildNewBatchTransaction(oldBatchTransaction, transactionIndexCuasedException);

            var reachedMaxTry = IsReachedToMaxRetryCount(batchTransaction);
            oldBatchTransaction.IsProcessCompleted = reachedMaxTry;

            if (reachedMaxTry)
            {
                await SaveAsFailedAsync(batchTransaction);
                return;
            }

            var exQ = QueueExecutorZoneManager.TryGet(exQname);
            if (exQname == null)
            {
                _logger.LogWarning($"failed to find exQ:{exQname}. msqReqId :{batchTransaction.RequestId}. try to send it to BtmException q");
               exQ = QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmException);
            }
            Requeue(batchTransaction, exQ);
        }

        #region private methods
        private async Task SaveAsFailedAsync(BatchTransaction batchTransaction)
        {
            try
            {
                if (await SaveInDbAsync(batchTransaction))
                    return;

                _logger.LogError($"Error in saving failed transaction to database with reqId : {batchTransaction.RequestId}");
                Requeue(batchTransaction, QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmExceptionPool));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in saving failed transaction to database with reqId : {batchTransaction.RequestId} - {ex.Message}");
                Requeue(batchTransaction, QueueExecutorZoneManager.Get(ActiveMqQueueName.BtmExceptionPool));
            }

        }

        protected virtual async Task<bool> SaveInDbAsync(BatchTransaction batchTransaction)
        {
            using (var context = new TransactionsContext())
            {
                await context.BTMExceptionPools.AddAsync(new BTMExceptionPool
                {
                    Id = Guid.NewGuid().ToString(),
                    RequestId = batchTransaction.RequestId,
                    InsertDate = DateTime.Now,
                    CorrelationID = batchTransaction.NMSCorrelationID,
                    Body = batchTransaction.ToProcess.ToJson(),
                    Properties = new
                    {
                        batchTransaction.IsSync,
                        batchTransaction.ClientId,
                        batchTransaction.RetryCount,
                        batchTransaction.Zone,
                        batchTransaction.Delay
                    }.ToJson()
                });

                return await context.SaveChangesAsync() > 0;
            }
        }

        private void Requeue(BatchTransaction batchTransaction, QueueExecutorZone queueName)
        {
            _logger.LogInformation($@"RC:{batchTransaction.RetryCount} - send {queueName}");
            if (_activeMqHandler.SendToQueue(batchTransaction, queueName).Result)
                return;

            _logger.LogWarning($@"RC:{batchTransaction.RetryCount} - Cid:{batchTransaction.NMSCorrelationID} NoAck Failed Send {queueName} msg:{batchTransaction.ToSafeJson()}");
        }

        private bool IsReachedToMaxRetryCount(BatchTransaction batchTransaction)
        {
            return GetMaxRetryCount() < batchTransaction.RetryCount;
        }

        protected virtual int GetMaxRetryCount()
        {
            return _options.Queues.TransactionInfo.ExceptionMaxTryCount;
        }
        protected virtual int GeExceptionTryDelay()
        {
            return _options.Queues.TransactionInfo.ExceptionTryDelay;
        }

        private BatchTransaction BuildNewBatchTransaction(BatchTransaction oldBatchTransaction, int index)
        {
            var batchTransaction = oldBatchTransaction.Clone();
            batchTransaction.RetryCount++;
            batchTransaction.Delay = GeExceptionTryDelay();
            batchTransaction.ToProcess.RemoveRange(0, index);
            return batchTransaction;
        }

        #endregion
    }
}
