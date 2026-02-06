using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTM.Domain.Transactions.Repositories
{
    public interface ITransactionCommandRepository
    {
        Task<Transaction> GetByTransactionIdAsync(string id);
        Task ReloadTransaction(Transaction transaction);

        Task<bool> AddIfNotExist(Transaction entityModel, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime, DateTime? nodeStartDateTime);

        //todo: find a better solution- for now it supports orm with change tracker
        Task<int> ThraedSafeUpdate();
        Task<List<Transaction>> GetByTransactionIdsAsync(List<string> ids);
    }
}
