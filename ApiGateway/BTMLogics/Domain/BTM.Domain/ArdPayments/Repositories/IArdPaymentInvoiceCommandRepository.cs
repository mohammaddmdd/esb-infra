using System.Threading.Tasks;
using BTM.Domain.ArdPayments.Entities;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.ArdPayments.Repositories
{
    public interface IArdPaymentInvoiceCommandRepository
    {
        Task<ArdPaymentInvoice> GetByTokenId(string tokenId);
        Task<ArdTransaction> GetVerifyPendingArdTransactionByTokenId(string tokenId);

        Task Add(ArdPaymentInvoice ardPaymentInvoice);
        Task Update();
    }
}
