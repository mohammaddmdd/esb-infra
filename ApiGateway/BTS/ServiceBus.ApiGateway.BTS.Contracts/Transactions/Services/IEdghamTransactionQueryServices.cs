using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions
{
    public interface IEdghamTransactionQueryServices
    {
        Task<ApiResult<EdghamTransactionStatusDTO>> GetEdghamStatus(TransactionSmallFilter model);
        Task<ApiResult<IEnumerable<EdghamTransactionPeriodDTO>>> GetEdghamTransactionReport(EdghamTransactionReportFilter model);

    }
}
