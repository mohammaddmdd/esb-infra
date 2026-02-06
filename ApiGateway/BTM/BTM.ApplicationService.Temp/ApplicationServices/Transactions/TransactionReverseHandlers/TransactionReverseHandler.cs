using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Transactions;
using BTM.Domain.Transactions.Exceptions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers
{
    public abstract class TransactionReverseHandler
    {
        #region properties & constructors
        protected bool TotalReverseResult = true;
        protected bool IsRequierdChangeTrx = true;
        protected string LastUnsuccessMsg = "";
        protected int LastUnsuccessRsCode = 1981;
        protected bool GetReversedResult;
        protected List<ReverseCollectionItem> ReverseCollection;
        protected List<object> ReversedCollection;
        protected TransactionState? transactionState = null;

        protected IGeneralReverseManager GeneralReverseManager;
        protected Transaction Transaction;
        protected ILogger Logger;
        private Options _options;
        private string _token;
        protected TransactionsContext DbContext;
        protected IMemoryCache _memoryCache;

        protected TransactionReverseHandler(Transaction transaction,
                                            TransactionsContext dbContext,
                                            IGeneralReverseManager generalReverseManager,
                                            ILogger logger,
                                            Options options,
                                            IMemoryCache memoryCache,
                                            string token = null)
        {
            GeneralReverseManager = generalReverseManager;
            Transaction = transaction;
            DbContext = dbContext;
            Logger = logger;
            _options = options;
            _token = token;
            _memoryCache = memoryCache;
            
        }
        #endregion

        public async Task<List<object>> ReverseAndGetReversedCollection(string tranKindReversedFaileMessage, bool? forceReverse = null)
        {
            GetReversedResult = true;

            await ExtractReverseCollection();
            CheckEmptinessOfReverseCollection();
            CheckIfAllReverseCollectionItemsReversedBefore();
            ExtractAlreadyReversedCollection();
            FilteritemsThatNotReversedBefore();
            await DoReverseAndCollectReversedResultIfNeed(tranKindReversedFaileMessage, forceReverse);
            await CheckReverseResultAsync();
            await UpdateAsync();

            return ReversedCollection;
        }

        public async Task Reverse(
            Transaction transaction, IGeneralReverseManager generalReverseManager, ILogger logger, string tranKindReversedFaileMessage)
        {
            GetReversedResult = false;
            GeneralReverseManager = generalReverseManager;
            Transaction = transaction;
            Logger = logger;

            await ExtractReverseCollection();
            FilteritemsThatNotReversedBefore();
            CheckEmptinessOfReverseCollection();
            await DoReverseAndCollectReversedResultIfNeed(tranKindReversedFaileMessage);
            await CheckReverseResultAsync();
            await UpdateAsync();
        }

        #region private & protected methods
        private async Task UpdateAsync()
        {
            if (!transactionState.HasValue)
                if (IsRequierdChangeTrx)
                    transactionState = TransactionState.Reversed;
                else
                    transactionState = Transaction.EsbResponseRsCode == 1 ? TransactionState.Success : TransactionState.Failed;

            Transaction.State = transactionState;
            await DbContext.SaveChangesAsync();

        }

        private void FilteritemsThatNotReversedBefore()
        {
            ReverseCollection = ReverseCollection
                .Where(a => !a.IsReversed)
                .OrderByDescending(a => a.FlowIndex)
                .ToList();
        }

        private void ExtractAlreadyReversedCollection()
        {
            ReversedCollection = ReverseCollection
                   .Where(a => a.IsReversed)
                   .Select(a => a.ReverseTransaction)
                   .Cast<object>()
                   .ToList();
        }

        private void CheckEmptinessOfReverseCollection()
        {
            if (!ReverseCollection.Any())
                throw new NotFoundReverseCollectionException();
        }
        private void CheckIfAllReverseCollectionItemsReversedBefore()
        {
            if (ReverseCollection.All(a => a.IsReversed))
                throw new AlreadyReversedTransactionException(ReverseCollection.Select(a => a.ReverseTransaction));
        }

        protected abstract Task ExtractReverseCollection();
        protected abstract Task DoReverseAndCollectReversedResultIfNeed(string tranKindReversedFaileMessage, bool? forceReverse = null);
        protected abstract Task CheckReverseResultAsync();

        #endregion
    }
}

