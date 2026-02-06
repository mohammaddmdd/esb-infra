using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions
{
    public interface ITransactionCommandServices
    {
        Task<ApiResult<GetOrInserResultDTO>> GetOrInsertVer01(InsertOrUpdateTransaction model);
        Task<ApiResult<GetOrInserResultDTO>> GetOrInsertVer02(InsertOrUpdateTransaction model);
        Task<ApiResult<bool>> UpdateState(UpdateTransactionState model);
        Task<ApiResult<IEnumerable<object>>> Reverse(ReverseTransactionCommand command);
    }
}
