using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Tests.Unit
{
    internal class TransactionExceptionHandlerWrapper : TransactionExceptionHandler
    {
        public bool IsSavedInDb { get; set; } = true;
        private int _maxRetryCount { get; set; }
        internal TransactionExceptionHandlerWrapper(ILogger<TransactionExceptionHandler> logger,
            IOptions<Configs.Options> options, 
            IActiveMqHandler activeMqHandler, 
            int maxRetryCount = 2 )
            : base(logger, options, activeMqHandler)
        {
            _maxRetryCount = maxRetryCount;
        }

        protected override int GetMaxRetryCount()
        {
            return _maxRetryCount;
        }

        protected override int GeExceptionTryDelay()
        {
            return 1000;
        }

        protected override async Task<bool> SaveInDbAsync(BatchTransaction batchTransaction)
        {
            return IsSavedInDb;
        }
    }
}
