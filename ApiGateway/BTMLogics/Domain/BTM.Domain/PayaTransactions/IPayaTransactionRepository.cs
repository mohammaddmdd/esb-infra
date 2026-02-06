using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTM.Domain.PayaTransactions
{
    public interface IPayaTransactionRepository
    {
        Task<List<PayaTransaction>> GetPayaTransactionsByAsync(PayaFilter filter);
    }
}
