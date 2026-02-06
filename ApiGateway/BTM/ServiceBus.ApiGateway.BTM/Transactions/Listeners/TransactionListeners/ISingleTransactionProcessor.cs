using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public interface ISingleTransactionProcessor
    {
        Task Process(SingleTransaction transaction);
    }
}
