using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Filters;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Services
{
    public interface IArdPaymentQueryServices 
    {
        Task<ApiResult<ArdPaymentInvoiceDTO>> GetInvoice(ArdPaymentInvoiceFilter filter);
    }
}
