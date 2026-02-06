using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions
{
    public interface ITransactionQueryServices
    {
        Task<ApiResult<bool>> InquiryTransactionStatusAsync(TransactionIdFilter filter);
        Task<ApiResult<GetOrInserResultDTO>> CheckExistsByTransactionId(TransactionExistenceFilter model);
        Task<ApiResult<GetRequestTransactionIdDTO>> GetRequestTransactionId(TransactionSmallFilter model);
    }
}
