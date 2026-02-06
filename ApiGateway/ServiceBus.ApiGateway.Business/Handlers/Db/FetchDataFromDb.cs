using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ServiceBus.ApiGateway.Business.Handlers.Db
{
    public static class FetchDataFromDb
    {
        public static async Task<List<T>> ToListWithNoLockAsync<T>(this IQueryable<T> query, Expression<Func<T, bool>> expression = null, string dbType = "SQL")
        {
            List<T> result = default;
            using (var scope = CreateTrancation(dbType))
            {
                if (expression != null)
                {
                    query = query.Where(expression);
                }
                result = await query.ToListAsync();
                scope.Complete();
            }
            return result;
        }
        private static TransactionScope CreateTrancation(string dbType)
        {
            return new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions()
                {
                    IsolationLevel = dbType == "SQL" ? IsolationLevel.ReadUncommitted : IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled);
        }
    }
}
