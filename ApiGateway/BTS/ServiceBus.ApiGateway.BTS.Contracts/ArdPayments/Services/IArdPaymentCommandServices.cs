using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Commands;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using System;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs;

namespace ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Services
{
    public interface IArdPaymentCommandServices
    {
        Task<ApiResult<DateTime>> AddUpdateInvoice(AddOrUpdateArdPaymentInvoiceCommand command);

        Task<ApiResult<ArdPaymentInvoiceDTO>> CancelTransaction(AddOrUpdateArdPaymentInvoiceCommand command);
    }
}
