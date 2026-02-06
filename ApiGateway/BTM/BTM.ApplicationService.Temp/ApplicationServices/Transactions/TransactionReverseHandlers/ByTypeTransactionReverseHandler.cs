using System.Threading.Tasks;
using BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers;
using BTM.ApplicationService.Temp.Business;
using Microsoft.Extensions.Logging;
using BTM.Domain.Transactions.Exceptions;
using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.BTM.Configs;
using Microsoft.Extensions.Options;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.ApplicationServices.Transactions.TransactionReverseHandlers
{
    public class ByTypeTransactionReverseHandler : TransactionReverseHandler
    {
        public ByTypeTransactionReverseHandler(Transaction transaction,
                                               TransactionsContext dbContext,
                                               IGeneralReverseManager generalReverseManager,
                                               ILogger logger,
                                               IMemoryCache memoryCache, Options options)
            : base(transaction, dbContext, generalReverseManager, logger, options, memoryCache) { }

        protected override async Task ExtractReverseCollection()
        {
            Logger.LogInformation($"Req- {Transaction.RequestId} - Rev OldVer TrxId: {Transaction.TransactionId}");
            ReverseCollection = GeneralReverseManager.GetReverseCollection(Transaction);
        }

        protected override async Task DoReverseAndCollectReversedResultIfNeed(string tranKindReversedFaileMessage, bool? forceReverse = null)
        {
            foreach (var item in ReverseCollection)
            {
                var (reverseObj, isSuccess) = await item.ReverseManager.DoReverseVer01(item.RequestId, item.TransactionId, item.RequestTransactionId);
                if (!isSuccess)
                    TotalReverseResult = false;

                if (!TotalReverseResult && !Transaction.SkipFailedReverse)
                    break;

                if (GetReversedResult && isSuccess)
                    ReversedCollection.Add(GeneralReverseManager.GetReverseData((BaseTransactionModel)reverseObj));
            }
        }

        protected override Task CheckReverseResultAsync()
        {
            if (TotalReverseResult)
                return Task.CompletedTask;

            throw new FaildToReverseTransacionException();
        }
    }
}

