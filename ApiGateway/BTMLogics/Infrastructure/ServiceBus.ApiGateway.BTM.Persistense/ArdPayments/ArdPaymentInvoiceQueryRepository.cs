using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.ArdPayments.Repositories;
using BTM.Domain.ArdPayments.Entities;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.ArdPayments
{
    public class ArdPaymentInvoiceQueryRepository : IArdPaymentInvoiceQueryRepository
    {
        #region properties & constructors
        private readonly QueryContext _context;

        public ArdPaymentInvoiceQueryRepository(QueryContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<ArdPaymentInvoice> GetInvoiceAndItsItemsByTokenId(string tokenId)
        {
            return await _context.ArdPaymentInvoices
                            .Include("ArdPaymentInvoiceItems")
                            .FirstOrDefaultAsync(predicate: a => a.TokenId == tokenId);
        }

        public async Task<ArdTransaction> GetLastTransactionForFailedInvoice(string tokenId)
        {
            var transactions = _context.ArdTransactions
                .Where(predicate: a => a.TokenId == tokenId && a.State == ArdInvoiceTransferState.TransferFailed);

            return await transactions.FirstOrDefaultAsync(predicate: a => a.InsertDate == transactions.Max(b => b.InsertDate));
        }
    }
}
