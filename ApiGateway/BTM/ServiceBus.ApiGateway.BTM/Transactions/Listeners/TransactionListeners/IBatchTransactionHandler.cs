using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public interface IBatchTransactionHandler 
    {
        Task HandleAsync(BatchTransaction batchTransaction, int retryCount = 0);
    }
}
