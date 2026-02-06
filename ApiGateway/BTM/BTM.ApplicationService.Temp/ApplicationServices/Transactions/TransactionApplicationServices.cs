using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers;
using BTM.ApplicationService.Temp.Business;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.Transactions.Exceptions;

namespace ServiceBus.ApiGateway.BTM.ApplicationServices.Transactions
{

    public interface ITransactionApplicationServices
    {
        Task ReverseAsync(string transactionId, string tranKindReversedFaileMessage, string metaData = null);
        Task<IEnumerable<object>> ReverseAndGetReversedCollectionAsync(string transactionId, string tranKindReversedFaileMessage, string token = null, bool forceReverse = false);
    }
    public class TransactionApplicationServices : ITransactionApplicationServices
    {
        protected readonly IReverseHandlerFactory _reverseHandlerFactory;
        private readonly TransactionsContext _dbContext;
        private IGeneralReverseManager _generalReverseManager;
        private readonly ILogger<TransactionApplicationServices> _logger;

        public TransactionApplicationServices(TransactionsContext dbContext,
            IGeneralReverseManager generalReverseManager, ILogger<TransactionApplicationServices> logger,
            IReverseHandlerFactory reverseHandlerFactory)
        {
            _dbContext = dbContext;
            _generalReverseManager = generalReverseManager;
            _logger = logger;
            _reverseHandlerFactory = reverseHandlerFactory;
        }

        public async Task<IEnumerable<object>> ReverseAndGetReversedCollectionAsync(string transactionId, string tranKindReversedFailMessage, string token = null, bool forceReverse = false)
        {
            var transaction = await _dbContext.Transactions.FirstOrDefaultAsync(a => a.TransactionId == transactionId);
            if (transaction == null)
                throw new NotFoundTransacionException();

            transaction.CheckReversibility(forceReverse);
            transaction.CheckIfReversedBeforeOrInNotSucceedNotReversedSate();

            var reverseHandler = _reverseHandlerFactory.GetReverseHandler(transaction, token);

            var reversedCollection = await reverseHandler.ReverseAndGetReversedCollection(tranKindReversedFailMessage, forceReverse);

            return reversedCollection;

        }

        public async Task ReverseAsync(string transactionId, string tranKindReversedFaileMessage, string metaData = null)
        {
            var transaction = await _dbContext.Transactions.FirstOrDefaultAsync(a => a.TransactionId == transactionId);
            if (transaction == null)
                throw new NotFoundTransacionException();

            transaction.CheckReversibility();

            var reverseHandler = _reverseHandlerFactory.GetReverseHandler(transaction, metaData);

            await reverseHandler.Reverse(transaction, _generalReverseManager, _logger, tranKindReversedFaileMessage);

        }
    }
}
