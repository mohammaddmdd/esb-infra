using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class NodeService : INodeService
    {
        private readonly BaseContext context;
        private readonly INodeExceptionFactory nodeExceptionFactory;
        private readonly IAMQueueExceptionFactory aMQueueExceptionFactory;
        private readonly ILogger<NodeService> _logger;

        public NodeService(BaseContext context, INodeExceptionFactory nodeExceptionFactory,
            IAMQueueExceptionFactory aMQueueExceptionFactory,
            ILogger<NodeService> logger
            )
        {
            this.context = context;
            this.nodeExceptionFactory = nodeExceptionFactory;
            this.aMQueueExceptionFactory = aMQueueExceptionFactory;
            _logger = logger;
        }

        public async Task<Node> AddAsync(string ip, string machineName)
        {
            _logger.LogInformation("Starting AddAsync: ip: {Ip}, machineName: {MachineName}", ip, machineName);

            if (await context.Nodes.AnyAsync(a => a.MachineName == machineName && a.Ip == ip))
            {
                _logger.LogWarning("Duplicate Node detected: ip: {Ip}, machineName: {MachineName}", ip, machineName);
                throw nodeExceptionFactory.DuplicateNode(machineName);
            }

            var entity = new Node();
            entity.Ip = ip;
            entity.MachineName = machineName;

            context.Add(entity);
            try
            {
                await context.SaveChangesAsync();
                _logger.LogInformation("Node added successfully: Id: {Id}, ip: {Ip}, machineName: {MachineName}", entity.Id, ip, machineName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding Node: ip: {Ip}, machineName: {MachineName}", ip, machineName);
                throw;
            }
            return entity;
        }

        public async Task<List<Node>> GetListAsync()
        {
            _logger.LogInformation("Starting GetListAsync for Nodes");
            return await context.Nodes.ToListAsync();
        }

        public async Task RemoveAsync(int id)
        {
            _logger.LogInformation("Starting RemoveAsync: id: {Id}", id);

            var entity = await context.Nodes.FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null)
            {
                _logger.LogWarning("Node not found for removal: id: {Id}", id);
                throw nodeExceptionFactory.NodeNotFound(id);
            }

            _logger.LogInformation($"Node found for removal. entity : {entity.ToSafeJson()}");

            context.Nodes.Remove(entity);
            try
            {
                await context.SaveChangesAsync();
                _logger.LogInformation("Node removed successfully: id: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while removing Node: id: {Id}", id);
                throw;
            }
        }

        public async Task<Node> UpdateAsync(int id, string ip, string machineName)
        {
            _logger.LogInformation("Starting UpdateAsync: id: {Id}, ip: {Ip}, machineName: {MachineName}", id, ip, machineName);

            var entity = await context.Nodes.FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null)
            {
                _logger.LogWarning("Node not found for update: id: {Id}", id);
                throw nodeExceptionFactory.NodeNotFound(id);
            }

            _logger.LogInformation($"Node found for update: entity : {entity.ToSafeJson()}");

            entity.Ip = ip;
            entity.MachineName = machineName;

            context.Nodes.Update(entity);
            try
            {
                await context.SaveChangesAsync();
                _logger.LogInformation("Node updated successfully: id: {Id}, ip: {Ip}, machineName: {MachineName}", id, ip, machineName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating Node: id: {Id}", id);
                throw;
            }
            return entity;
        }

        private async Task<Node> GeNode(int id)
        {
            var entity = await context.Nodes.FindAsync(id);
            if (entity == null)
                throw new EntityNotFoundException($"Node not found by id: {id} ", typeof(Node), id.ToString());

            return entity;
        }

        public async Task<List<AMQueueNode>> GetAMQueueNodesAsync()
        {
            _logger.LogInformation("Starting GetAMQueueNodesAsync");
            return await context.AMQueueNodes.ToListAsync();
        }

        public async  Task<List<AMQueueNode>> GetAMQueueNodesAsync(Guid amQueueId)
        {
            _logger.LogInformation("Starting GetAMQueueNodesAsync: amQueueId: {AmQueueId}", amQueueId);
            return await context.AMQueueNodes.Where(x => x.AMQueueId == amQueueId).
                Include(x => x.Node).ToListAsync();
        }

        public async Task<int[]> GetNodeListAsync(Guid aMQueueId)
        {
            _logger.LogInformation("Starting GetNodeListAsync: aMQueueId: {AMQueueId}", aMQueueId);

            var result = await context.AMQueueNodes
                                       .Where(m => m.AMQueueId == aMQueueId)
                                       .Select(s => s.NodeId)
                                       .ToArrayAsync();

            _logger.LogInformation("GetNodeListAsync completed: aMQueueId: {AMQueueId}", aMQueueId);
            return result;

        }

        public async Task AddAMQueueNodeAsync(Guid amQueueId, IEnumerable<int> nodes)
        {
            _logger.LogInformation($"Starting AddAMQueueNodeAsync: amQueueId: {amQueueId}, nodesCount: {nodes?.ToSafeJson()}");

            try
            {
                var appSetting = await context.AMQueues.FirstOrDefaultAsync(x => x.Id == amQueueId);
                if (appSetting == null)
                {
                    _logger.LogWarning("AMQueue not found: amQueueId: {AmQueueId}", amQueueId);
                    throw aMQueueExceptionFactory.AMQueueNotFound(amQueueId);
                }

                _logger.LogInformation("AMQueue found: amQueueId: {AmQueueId}", amQueueId);

                // remove
                var aMQueueNodes = context.AMQueueNodes.Where(s => s.AMQueueId == amQueueId).ToList();
                var diff_Remove = aMQueueNodes.Select(s => s.NodeId).Except(nodes);
                if (diff_Remove.Count() > 0)
                {
                    _logger.LogInformation("Removing {Count} AMQueueNodes: amQueueId: {AmQueueId}", diff_Remove.Count(), amQueueId);
                    foreach (var item in diff_Remove)
                    {
                        var amNode = aMQueueNodes.FirstOrDefault(s => s.NodeId == item);
                        context.AMQueueNodes.Remove(amNode);
                    }
                }

                // add
                var diff_Add = nodes.Except(aMQueueNodes.Select(s => s.NodeId));
                if (diff_Add.Count() > 0)
                {
                    _logger.LogInformation("Adding {Count} new AMQueueNodes: amQueueId: {AmQueueId}", diff_Add.Count(), amQueueId);
                    var lst = new List<AMQueueNode>();
                    foreach (var item in diff_Add)
                    {
                        var moduleApi = await context.Nodes.FirstOrDefaultAsync(x => x.Id == item);
                        if (moduleApi == null)
                        {
                            _logger.LogWarning("Node not found: nodeId: {NodeId}", item);
                            throw nodeExceptionFactory.NodeNotFound(item);
                        }

                        var prevAMQueueNode = await context.AMQueueNodes.FirstOrDefaultAsync(x => x.AMQueueId == amQueueId && x.NodeId == item);
                        if (prevAMQueueNode != null)
                        {
                            _logger.LogWarning("Duplicate AMQueueNode detected: nodeId: {NodeId}, amQueueId: {AmQueueId}", item, amQueueId);
                            throw nodeExceptionFactory.DuplicateAMqueueNode(item, amQueueId);
                        }

                        lst.Add(new AMQueueNode()
                        {
                            AMQueueId = amQueueId,
                            NodeId = item
                        });
                    }
                    context.AMQueueNodes.AddRange(lst);
                }

                appSetting.LastModifiedDate = DateTime.Now;

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation("AMQueueNodes updated successfully: amQueueId: {AmQueueId}", amQueueId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError while updating AMQueueNodes: amQueueId: {AmQueueId}", amQueueId);
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Add AMQueueNode Error: amQueueId: {AmQueueId}", amQueueId);
                throw nodeExceptionFactory.InsertAMQueueNodeError(0, amQueueId, ex.InnerException?.ToString());
            }
        }

        public async Task DeleteAMQueueNodeAsync(Guid amQueueId, int nodeId)
        {
            _logger.LogInformation("Starting DeleteAMQueueNodeAsync: amQueueId: {AmQueueId}, nodeId: {NodeId}", amQueueId, nodeId);

            var appSetting = await context.AMQueues.FirstOrDefaultAsync(x => x.Id == amQueueId);
            if (appSetting == null)
            {
                _logger.LogWarning("AMQueue not found: amQueueId: {AmQueueId}", amQueueId);
                throw aMQueueExceptionFactory.AMQueueNotFound(amQueueId);
            }

            _logger.LogInformation($"amQueue founded for deletation . appSetting : {appSetting.ToSafeJson()}");

            var moduleApi = await context.Nodes.FirstOrDefaultAsync(x => x.Id == nodeId);
            if (moduleApi == null)
            {
                _logger.LogWarning("Node not found: nodeId: {NodeId}", nodeId);
                throw nodeExceptionFactory.NodeNotFound(nodeId);
            }

            _logger.LogInformation($"moduleApi founded for deletation . appSetting : {moduleApi.ToSafeJson()}");

            var prevAMQueueNode = await context.AMQueueNodes.
                FirstOrDefaultAsync(x => x.AMQueueId == amQueueId && x.NodeId == nodeId);
            if (prevAMQueueNode != null)
            {
                _logger.LogWarning("Duplicate AMQueueNode detected during delete: nodeId: {NodeId}, amQueueId: {AmQueueId}", nodeId, amQueueId);
                throw nodeExceptionFactory.DuplicateAMqueueNode(nodeId, amQueueId);
            }

            _logger.LogInformation("AMQueueNode found for deletion: nodeId: {NodeId}, amQueueId: {AmQueueId}", nodeId, amQueueId);
            context.AMQueueNodes.Remove(prevAMQueueNode);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("AMQueueNode deleted successfully: amQueueId: {AmQueueId}, nodeId: {NodeId}", amQueueId, nodeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting AMQueueNode: amQueueId: {AmQueueId}, nodeId: {NodeId}", amQueueId, nodeId);
                throw nodeExceptionFactory.InvalidAMQueueNodeDelete(nodeId, amQueueId, ex);
            }
        }
    }
}
