using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.ApplicationService.ArdPayments.Repositories;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using BTM.Domain.ArdPayments.Entities;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.ArdPayments
{
    public class ArdPaymentInvoiceCommandRepository : IArdPaymentInvoiceCommandRepository
    {
        #region properties & constructors
        private readonly TransactionsContext _context;

        public ArdPaymentInvoiceCommandRepository(TransactionsContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<ArdPaymentInvoice> GetByTokenId(string tokenId)
        {
            return await _context.ArdPaymentInvoices.FirstOrDefaultAsync(a => a.TokenId == tokenId);
        }

        public async Task<ArdTransaction> GetVerifyPendingArdTransactionByTokenId(string tokenId)
        {
            return  await _context.ArdTransactions.FirstOrDefaultAsync(
                            a => a.TokenId == tokenId &&
                            a.State == ArdInvoiceTransferState.VerifyPending);
        }

        public async Task Add(ArdPaymentInvoice ardPaymentInvoice)
        {
            await _context.ArdPaymentInvoices.AddAsync(ardPaymentInvoice);
            await _context.SaveChangesAsync();
        }

        public async Task Update()
        {
            await _context.SaveChangesAsync();
        }

    }
}
