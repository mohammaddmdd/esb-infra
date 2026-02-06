using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.PayaTransactions
{
    public interface IPayaTranasctinServices
    {
        Task<ApiResult<List<PayaTransactionDTO>>> GetFilteredPayaTransactionListAsync(PayaTransactionFilter filter);
    }
}
