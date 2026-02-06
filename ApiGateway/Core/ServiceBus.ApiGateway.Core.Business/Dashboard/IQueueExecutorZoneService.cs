using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IQueueExecutorZoneService
    {
        Task<List<ExecutorZone>> GetListAsync();
        Task<ExecutorZone> AddAsync(string queuName);
        Task RemoveAsync(int id);
        Task<ExecutorZone> UpdateAsync(int id, string queuName);
    }
}
