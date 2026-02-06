using BTM.Domain.Transactions;

namespace BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers
{
    public interface IReverseHandlerFactory
    {
        TransactionReverseHandler GetReverseHandler(Transaction transaction,string token = null);
    }
}
