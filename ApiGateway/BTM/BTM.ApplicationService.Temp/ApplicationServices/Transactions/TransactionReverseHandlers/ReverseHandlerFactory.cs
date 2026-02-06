using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Transactions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ApplicationServices.Transactions.TransactionReverseHandlers;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers
{
    public class ReverseHandlerFactory : IReverseHandlerFactory
    {
        private readonly TransactionsContext dbContext;
        private readonly IGeneralReverseManager generalReverseManager;
        protected readonly ILogger<ReverseHandlerFactory> logger;
        private readonly IMemoryCache memoryCache;
        private readonly Options options;

        public ReverseHandlerFactory(IGeneralReverseManager generalReverseManager,
                                     TransactionsContext dbContext,
                                     ILogger<ReverseHandlerFactory> logger,
                                     IMemoryCache memoryCache, Options options)
        {
            this.generalReverseManager = generalReverseManager;
            this.dbContext = dbContext;
            this.logger = logger;
            this.memoryCache = memoryCache;
            this.options = options;
        }

        public TransactionReverseHandler GetReverseHandler(Transaction transaction, string token = null)
        {
            if (transaction.IsReverseByKindStep())
                return new ByKindStepTransactionReverseHandler(transaction, dbContext, generalReverseManager, logger, memoryCache, token, options);

            return new ByTypeTransactionReverseHandler(transaction, dbContext, generalReverseManager, logger, memoryCache, options);
        }
    }
}
