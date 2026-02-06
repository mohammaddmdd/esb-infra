using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface INodeService
    {
        Task<List<Node>> GetListAsync();
        Task<Node> AddAsync(string ip, string machineName);
        Task RemoveAsync(int id);
        Task<Node> UpdateAsync(int id, string ip, string machineName);
        Task<int[]> GetNodeListAsync(Guid aMQueueId);
        Task<List<AMQueueNode>> GetAMQueueNodesAsync();
        Task<List<AMQueueNode>> GetAMQueueNodesAsync(Guid amQueueId);
        Task AddAMQueueNodeAsync(Guid amQueueId, IEnumerable<int> nodes);
        Task DeleteAMQueueNodeAsync(Guid amQueueId, int nodeId);
    }
}
