using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using BTM.Domain.DepositStateChangesTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.DepositStateChangesTransactions
{
    public class DepositStateChangesTransactionQueryRepository : IDepositStateChangesTransactionQueryRepository
    {
        #region properties & constructors
        private readonly QueryContext _context;

        public DepositStateChangesTransactionQueryRepository(QueryContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<DepositStateChangesTransaction> GetDepositStateChangesByAsync(AhkamTransactionFilter filter)
        {
            return await _context.DepositStateChangesTransaction
                .Where(depositState => depositState.BlockLetterNumber == filter.LetterNumber &&
                            depositState.AccountNumber == filter.AccountNumber &&
                            depositState.PersonCode == filter.PersonCode &&
                            depositState.IsSuccess &&
                            depositState.TransactionType == TransactionKind.BlockDeposit)
                .FirstOrDefaultAsync();


        }

    }
}
