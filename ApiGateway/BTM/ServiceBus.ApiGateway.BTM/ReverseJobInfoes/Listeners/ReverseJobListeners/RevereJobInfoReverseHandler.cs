using System.Threading.Tasks;
using BTM.Domain.FailedReverseJobInfos;
using BTM.Domain.ReverseJobInfos;
using BTM.Domain.Transactions.Exceptions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.BTM.ApplicationServices.Transactions;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
//using ServiceBus.ApiGateway.BTM.Helpers;
using System;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners
{
    public class RevereJobInfoReverseHandler : JobMessageHandler<ReverseJobMessage>
    {
        #region properties & constructors
        private readonly TransactionsContext _dbContext;
        private readonly ITransactionApplicationServices _transactionApplicationServices;
        private readonly ILogger<RevereJobInfoReverseHandler> _logger;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly Configs.Options _options;

        public RevereJobInfoReverseHandler(TransactionsContext dbContext, Configs.Options options,
            ITransactionApplicationServices transactionApplicationServices, ILogger<RevereJobInfoReverseHandler> logger,
            IActiveMqHandler activeMqHandler) : base(logger)
        {
            _dbContext = dbContext;
            _transactionApplicationServices = transactionApplicationServices;
            _logger = logger;
            _options = options;
            _activeMqHandler = activeMqHandler;
        }
        #endregion

        protected override async Task Handle(ReverseJobMessage reverseJobMessage)
        {
            if (string.IsNullOrWhiteSpace(reverseJobMessage?.TransactionId))
            {
                _logger.LogError($"revJobMsg with no Tid: {reverseJobMessage?.TransactionId}.");
                return;
            }

            _logger.LogDebug($"proccessing reverseJobMessage begins - tranId- {reverseJobMessage.TransactionId}");
            ReverseJobInfo toReverse = null;
            try
            {
                toReverse = await _dbContext.ReverseJobInfos
                  .Include(i => i.Transaction)
                  .FirstOrDefaultAsync(a => a.TransactionId == reverseJobMessage.TransactionId);

                if (toReverse == null)
                {
                    _logger.LogInformation($"No reverseJob was found with- tranId- {reverseJobMessage.TransactionId}");
                    return;
                }

                if (IsReachedToMaxTryCount(toReverse))
                {
                    await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, FailedReverseStatus.SubTrxNotFound);
                    _logger.LogInformation($"reverseJobMessage reached to max allowed try count - tranId- {reverseJobMessage.TransactionId}");
                    return;
                }

                await Reverse(toReverse);

            }
            catch (DbUpdateConcurrencyException)
            {
                _logger.LogError($"concurrency issue: tranId- {reverseJobMessage.TransactionId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Req- {toReverse?.RequestId} - TrxId:{toReverse?.TransactionId} {ex.Message}");
                //await TryAgain(reverseJobMessage);
            }
        }
        #region private methods

        private async Task Reverse(ReverseJobInfo toReverse)
        {
            try
            {
                _logger.LogDebug($"Req- {toReverse.RequestId} - Try to Rev TrxId: {toReverse.TransactionId} tryCount: {toReverse.RetryCount}");
                await _transactionApplicationServices.ReverseAsync(toReverse.TransactionId, $"Failed-try{toReverse.RetryCount + 1}", toReverse.AccessToken);
                _dbContext.ReverseJobInfos.Remove(toReverse);
                await _dbContext.SaveChangesAsync();
            }

            catch (NotFoundTransacionException)
            {
                _logger.LogWarning($@"ReverseObj Trx not found TrxId:{toReverse.TransactionId}");

                toReverse.RetryCount++;
                if (IsReachedToOneTenthOfMaxTryCount(toReverse))
                    await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, FailedReverseStatus.TrxNotFound);
                else
                    await _dbContext.SaveChangesAsync();
            }
            catch (NotFoundReverseCollectionException)
            {
                LogCause(toReverse, "NotFoundReverseCollection");

                if (IsReachedToOneTenthOfMaxTryCount(toReverse))
                    await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, FailedReverseStatus.SubTrxNotFound);

                else
                {
                    toReverse.RetryCount++;
                    await _dbContext.SaveChangesAsync();
                }
            }
            catch (IrreversibleTransactionException)
            {
                LogCause(toReverse, "Irreversible");
                await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, FailedReverseStatus.IrreversibleTrx);
            }
            catch (VerifiedReversibleTransactionException)
            {
                LogCause(toReverse, "Verified");
                await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, FailedReverseStatus.VerifiedTrx);
            }
            catch (FaildToReverseTransacionException)
            {
                toReverse.RetryCount++;
                if (IsReachedToMaxTryCount(toReverse))
                    await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, FailedReverseStatus.MaxTry);
                else
                    await _dbContext.SaveChangesAsync();
            }
        }

        private bool IsReachedToMaxTryCount(ReverseJobInfo toReverse)
        {
            return toReverse.RetryCount >= _options.Job.ReverseJobInfo.MaxTryCount;
        }

        private void LogCause(ReverseJobInfo toReverse, string cause)
        {
            _logger.LogDebug($"Req- {toReverse.Transaction.RequestId} - {cause} TrxId:{toReverse.TransactionId}");
        }

        private async Task MoveFromReverseJobInfoToFailedJobInfoAsync(ReverseJobInfo toReverse, FailedReverseStatus status)
        {
            _dbContext.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(toReverse, status));
            _dbContext.ReverseJobInfos.Remove(toReverse);
            await _dbContext.SaveChangesAsync();
        }

        private bool IsReachedToOneTenthOfMaxTryCount(ReverseJobInfo toReverse)
        {
            return toReverse.RetryCount > _options.Job.ReverseJobInfo.MaxTryCount / 10;
        }



        //protected override async Task SetAsPoisionedPill(ReverseJobMessage message)
        //{
        //    await _activeMqHandler.SendToQueue(message.ToSafeJson(), ActiveMqQueueName.ReverseJobExceptionPool, message.RequestId, retryCount);
        //}

        //private async Task SaveAndTryAgain(ReverseJobMessage message)
        //{
        //    await _dbContext.SaveChangesAsync();
        //    //await _activeMqHandler.SendToQueue(message.ToSafeJson(), ActiveMqQueueName.ReverseJobExceptions, message.RequestId, retryCount);
        //}

        //private async Task TryAgain(ReverseJobMessage message)
        //{
        //    await _activeMqHandler.SendToQueue(message.ToSafeJson(), ActiveMqQueueName.ReverseJobExceptions, message.RequestId, retryCount);
        //}

        //private async Task SetAsFailed(ReverseJobMessage message, ReverseJobInfo toReverse, FailedReverseStatus failedReverseStatus)
        //{
        //    await MoveFromReverseJobInfoToFailedJobInfoAsync(toReverse, failedReverseStatus);
        //    //await SetAsPoisionedPill(message);
        //}

        #endregion
    }
}