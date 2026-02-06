using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IAMQueueService
    {
        Task<List<AMQueue>> GetAMQueueListAsync();
        Task<AMQueue> AddAMQueueAsync(AMQueue AMQueue);
        Task<AMQueue> UpdateAMQueueAsync(AMQueue aMQueue);
        Task DeleteAMQueueAsync(Guid aMQueueId);
        Task<bool> BulkUpdateEnabledAsync(IEnumerable<Guid> ids, bool enabled, CancellationToken cancellationToken);
        //Task AddNodeAsync(Guid aMQueueId, IEnumerable<int> nodes);
        //Task<int[]> GetNodeListAsync(Guid aMQueueId);

    }
}