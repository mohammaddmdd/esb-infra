using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.TransferCards;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.TransferCardsTransactions
{
    public class TransferCardQueryRepository : ITransferCardQueryRepository
    {
        #region properties & constructors
        private readonly QueryContext _context;

        public TransferCardQueryRepository(QueryContext context)
        {
            _context = context;
        }
        #endregion
        public async Task<List<TransferCardTransaction>> GetTransferCardToCardTransactionAsync(TransferCardDomainFilter filter)
        {
            var query = _context.TransferCardTransactions.Where(a => filter.TransactionTypes.Contains((int)a.TransactionType));

            if (!string.IsNullOrWhiteSpace(filter.ApprovalCode))
                query = query.Where(a => a.ApprovalCode == filter.ApprovalCode);
            if (!string.IsNullOrWhiteSpace(filter.TransactionId))
                query = query.Where(a => a.TransactionId == filter.TransactionId);
            if (filter.CheckSuccessStatus)
                query = query.Where(a => a.IsSuccess);

            return await query.ToListAsync();
        }
    }
}
