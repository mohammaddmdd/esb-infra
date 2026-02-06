using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ITransactionsFailedToProcessOverQueueService
    {
        Task<List<TransactionsFailedToProcessOverQueue>> Get(DateTime from, DateTime to, int maxPeriodDay);
        Task SendAsync(List<long> ids);
        Task<TransactionsFailedToProcessOverQueue> GetById(long id);
    }
}
