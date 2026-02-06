using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.TransferCardToCards
{
    public interface ITransferCardServices
    {
        Task<ApiResult<List<TransferCardDTO>>> GetTransferCardToCardTransactionAsync(TransferCardFilter filter);
    }
}
