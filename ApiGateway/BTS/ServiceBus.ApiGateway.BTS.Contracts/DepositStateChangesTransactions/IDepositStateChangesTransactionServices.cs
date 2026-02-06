using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.DepositStateChangesTransactions
{
    public interface IDepositStateChangesTransactionServices
    {
        Task<ApiResult<DepositStateChangesTransactionDTO>> GetBlockDepositDetailsAsync(AhkamTransactionFilterModel filter);
    }
}
