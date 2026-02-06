using System.Threading.Tasks;
using BTM.Domain.ArdPayments.Entities;

namespace BTM.Domain.ArdPayments.Repositories
{
    public interface IArdPaymentInvoiceQueryRepository
    {
        Task<ArdPaymentInvoice> GetInvoiceAndItsItemsByTokenId(string tokenId);
        Task<ArdTransaction> GetLastTransactionForFailedInvoice(string tokenId);
    }
}
