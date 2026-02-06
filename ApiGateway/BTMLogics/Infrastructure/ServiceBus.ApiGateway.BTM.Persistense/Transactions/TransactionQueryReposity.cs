using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Query;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.Transactions.Repositories;
using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.BTM.Domain;

namespace ServiceBus.ApiGateway.BTM.Persistense.Transactions
{
    public class TransactionQueryReposity : BaseQueryRepo, ITransactionQueryReposity
    {
        public TransactionQueryReposity(QueryContext context, ArchiveContext archiveContext,
            Options options)
            : base(options, context, archiveContext) { }

        public async Task<(List<Transaction>,string)> GetByTransactionIdsAsync(List<string> ids, bool bypassTrxDate)
        {
            var contexts = await GetDbContextsByTids(Context, ArchiveContext, ids, bypassTrxDate);
            var transactions = new List<Transaction>();
            string settleType = string.Empty; 
            foreach (var context in contexts)
            {
                var res = await GetByTransactionIdsAsync(context, ids);
                transactions.AddRange(res.Item1);
                if (!string.IsNullOrEmpty(res.Item2))
                    settleType = res.Item2; 
            }
            return (transactions,settleType);
        }

        public async Task<List<Transaction>> GetTransactionAndChildrenByDate(int clientId, DateTime from, DateTime to, bool bypassTrxDate)
        {
            var contexts = GetDbContextsByDate(Context, ArchiveContext, bypassTrxDate, from, to);
            var transactions = new List<Transaction>();

            foreach (var context in contexts)
                transactions.AddRange(await GetTransactionAndChildrenByDate(context, clientId, from, to));

            return transactions;
        }

        public async Task<Transaction> GetByTransactionIdAsync(string id, bool bypassTrxDate)
        {
            return await GetDbContextByTid(Context, ArchiveContext, id, bypassTrxDate)
                .Transactions.FirstOrDefaultAsync(a => a.TransactionId == id);
        }
        public async Task<Transaction> GetByTransactionAndItsDependenciesById(string id, bool bypassTrxDate)
        {
            return await GetDbContextByTid(Context, ArchiveContext, id, bypassTrxDate)
                .Transactions
                .Include(i => i.ChequeWithrawTransactions)
                .Include(i => i.InstallmentPaymentTransactions)
                .Include(i => i.IssueTransactions)
                .Include(i => i.ReverseJobInfos)
                .Include(i => i.PayaTransactions)
                .Include(i => i.SatnaTransactions)
                .FirstOrDefaultAsync(f => f.TransactionId == id);
        }

        #region private methods
        private static async Task<(List<Transaction>, string)> GetByTransactionIdsAsync(TransactionsContext context, List<string> ids)
        {
            string settleType = string.Empty;
            var transactionList = await context.Transactions.Where(a => ids.Any(b => b == a.TransactionId)).ToListAsync();
            if (transactionList.Any(t => t.TransactionKindStep.Contains("CompleteSettlement")))
            {
                var transaction = transactionList.FirstOrDefault(t => t.TransactionKindStep.Contains("CompleteSettlement"));
                settleType = context.CompleteSettlementTransactions.FirstOrDefault(c => c.TransactionId == transaction.TransactionId)?.ToolCode;
            }

            return (transactionList, settleType);
        }
        private static Task<List<Transaction>> GetTransactionAndChildrenByDate(TransactionsContext context, int clientId, DateTime from, DateTime to)
        {
            return context.Transactions
                .Include(i => i.ChequeWithrawTransactions)
                .Include(i => i.InstallmentPaymentTransactions)
                .Include(i => i.IssueTransactions)
                .Where(w => (w.ClientId == clientId && clientId != 0) || clientId == 0)
                .Where(w => w.InsertDate >= from)
                .Where(w => w.InsertDate <= to)
                .Where(w => w.IssueTransactions.Any() || w.InstallmentPaymentTransactions.Any() ||
                            w.ChequeWithrawTransactions.Any())
                .OrderBy(o => o.InsertDate)
                .AsNoTracking()
                .ToListAsync();
        }
        #endregion
    }
}
