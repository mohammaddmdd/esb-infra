using System.Threading.Tasks;

namespace BTM.Domain.DepositStateChangesTransactions
{

    public interface IDepositStateChangesTransactionQueryRepository
    {
        Task<DepositStateChangesTransaction> GetDepositStateChangesByAsync(AhkamTransactionFilter filter);
    }
}
