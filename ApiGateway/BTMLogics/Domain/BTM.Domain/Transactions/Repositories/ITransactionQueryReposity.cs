using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTM.Domain.Transactions.Repositories
{
    public interface ITransactionQueryReposity
    {
        Task<(List<Transaction>,string)> GetByTransactionIdsAsync(List<string> ids, bool bypassTrxDate);
        Task<Transaction> GetByTransactionIdAsync(string id, bool bypassTrxDate);
        Task<Transaction> GetByTransactionAndItsDependenciesById(string transactionId, bool bypassTrxDate);
        Task<List<Transaction>> GetTransactionAndChildrenByDate(int clientId, DateTime from, DateTime to, bool bypassTrxDate);
    }
}
