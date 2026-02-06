using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Query;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.PayaTransactions;
using ServiceBus.ApiGateway.BTM.Domain;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.PayaTransactions
{
    public class PayaTransactionRepository : BaseQueryRepo, IPayaTransactionRepository
    {
        public PayaTransactionRepository(QueryContext context, ArchiveContext archiveContext, 
            Options options)
                    : base(options, context, archiveContext) { }

        public async Task<List<PayaTransaction>> GetPayaTransactionsByAsync(PayaFilter filter)
        {
            var contexts = new List<TransactionsContext> { Context };
            var transactions = new List<PayaTransaction>();
         
            if (filter.FromRegistrationDate.HasValue || filter.ToRegistrationDate.HasValue)
                contexts = GetDbContextsByDate(Context, ArchiveContext, filter.BypassTrxDate ,filter.FromRegistrationDate, filter.ToRegistrationDate);

            foreach (var context in contexts)
                transactions.AddRange(await GetPayaTransactionsByFilterAsync(context, filter));
            
            return transactions;
        }

        private async Task<List<PayaTransaction>> GetPayaTransactionsByFilterAsync(TransactionsContext context, PayaFilter filter)
		{
			return await GetPaya(context, filter);
		}

		public static async Task<List<PayaTransaction>> GetPaya(TransactionsContext context, PayaFilter filter)
		{
			var queryableTransaction = context.PayaTransactions.AsQueryable();
			if (filter.EndToEndIds.Count > 0)
				queryableTransaction = queryableTransaction.Where(x => filter.EndToEndIds.Contains(x.EndToEndId));
			if (filter.ReferenceNumbers.Count > 0)
				queryableTransaction = queryableTransaction.Where(x => filter.ReferenceNumbers.Contains(x.ShaparakReferenceNumber));
			if (filter.TrackingNumbers.Count > 0)
				queryableTransaction = queryableTransaction.Where(x => filter.TrackingNumbers.Contains(x.ShaparakTrackingNumber));
			if (filter.SourceIbans.Count > 0)
				queryableTransaction = queryableTransaction.Where(x => filter.SourceIbans.Contains(x.SourceDepositNumber));
			if (filter.DestinationIbans.Count > 0)
				queryableTransaction = queryableTransaction.Where(x => filter.DestinationIbans.Contains(x.DestinationIBAN));

			if (!string.IsNullOrEmpty(filter.FromAmount))
				queryableTransaction = queryableTransaction.Where(x => Convert.ToInt64(x.Amount) >= Convert.ToInt64(filter.FromAmount));
			if (!string.IsNullOrEmpty(filter.ToAmount))
				queryableTransaction = queryableTransaction.Where(x => Convert.ToInt64(x.Amount) <= Convert.ToInt64(filter.ToAmount));

			if (!string.IsNullOrEmpty(filter.TransferType))
				queryableTransaction = queryableTransaction.Where(x => (int)x.TransactionType == Convert.ToInt32(filter.TransferType));

			if (filter.FromRegistrationDate != null)
				queryableTransaction = queryableTransaction.Where(x => x.RegistrationDate >= filter.FromRegistrationDate);
			if (filter.ToRegistrationDate != null)
				queryableTransaction = queryableTransaction.Where(x => x.RegistrationDate <= filter.ToRegistrationDate);

			if (filter.FromTransferDate != null)
				queryableTransaction = queryableTransaction.Where(x => x.ActivationDateTime >= filter.FromTransferDate);
			if (filter.ToTransferDate != null)
				queryableTransaction = queryableTransaction.Where(x => x.ActivationDateTime <= filter.ToTransferDate);
			var a = queryableTransaction.Include(x => x.Transaction).ToQueryString();
			return await queryableTransaction.Include(x => x.Transaction).ToListAsync();
		}
	}
}
