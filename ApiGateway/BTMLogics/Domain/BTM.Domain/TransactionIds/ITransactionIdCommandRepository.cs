using System.Threading.Tasks;

namespace BTM.Domain.TransactionIds
{
    public interface ITransactionIdCommandRepository
    {
        Task<bool> AddIfNotExist(TransactionId transactionId, bool bypassTrxDate, string senderNodeKey, string nodeKey);
    }
}
