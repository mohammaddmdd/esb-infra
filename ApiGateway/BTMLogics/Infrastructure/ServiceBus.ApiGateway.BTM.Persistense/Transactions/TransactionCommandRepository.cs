using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Command;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.Transactions.Repositories;
using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using System;
using Microsoft.Extensions.Options;

namespace ServiceBus.ApiGateway.BTM.Persistense.Transactions
{
    public class TransactionCommandRepository : EntityDuplicationProtecter<Transaction>, ITransactionCommandRepository
    {
        #region properties & constructors
        private readonly TransactionsContext _context;
        private readonly Domain.Options options;

        public TransactionCommandRepository(TransactionsContext context, Domain.Options options)
        {
            _context = context;
            this.options = options;
        }
        #endregion

        public async Task<bool> AddIfNotExist(Transaction transaction, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime, DateTime? nodeStartDateTime)
        {
            return await AddWithGaurdAsync(transaction, _context, senderNodeKey, nodeKey, senderNodeStartDateTime, nodeStartDateTime);
        }

        public async Task<int> ThraedSafeUpdate()//todo: only support orm with change tracker support
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new DataHasBeenChangedConcurrencyException();
            }
        }

        public async Task<Transaction> GetByTransactionIdAsync(string id)
        {
            return await _context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == id);
        }

        public async Task ReloadTransaction(Transaction transaction)
        {
            await _context.Entry(transaction).ReloadAsync();
        }

        protected override async Task Add(Transaction transaction, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime, DateTime? nodeStartDateTime)
        {
            await _context.Transactions.AddAsync(transaction);

            if (options.Btm.EnableTransactionTracker)
            {
                await _context.TransactionTrackers.AddAsync(new TransactionTracker
                {
                    TransactionId = transaction.TransactionId,
                    State = (int)transaction.State,
                    UpdaterNodeKey = nodeKey,
                    UpdaterStartedNodeTime = nodeStartDateTime.Value,
                    AppInsertDate = DateTime.Now,
                    RequesterNodeKey = senderNodeKey ?? "trx repo - not find",
                    SenderNodeCreationDateTime = senderNodeStartDateTime.Value,
                });
            }
            //return Task.FromResult(result);
        }

        public async Task<List<Transaction>> GetByTransactionIdsAsync(List<string> ids)
        {
            return await _context.Transactions.Where(a => ids.Any(b => b == a.TransactionId)).ToListAsync();
        }
    }
}
