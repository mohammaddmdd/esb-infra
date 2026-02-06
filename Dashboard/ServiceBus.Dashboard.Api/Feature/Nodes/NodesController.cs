using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Analytics;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.Nodes
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NodesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IInfraCacheService cacheService;
        private readonly INodeService nodeService;
        private readonly ILogger<NodesController> logger;

        public NodesController(
            INodeService nodeService,
            IMapper mapper,
             IInfraCacheService cacheService,
            ILogger<NodesController> logger)
        {
            this.nodeService = nodeService;
            this.mapper = mapper;
            this.cacheService = cacheService;
            this.logger = logger;
        }

        [ProducesResponseType(typeof(IEnumerable<NodeDTO>), StatusCodes.Status200OK)]
        [HttpGet()]
        public async Task<IEnumerable<NodeDTO>> GetNodes()
        {
            var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
            if (nodeKeys != null)
            {
                foreach (var item in nodeKeys)
                {
                    try
                    {
                        var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                        if (nodeDetail != null)
                            await nodeService.AddAsync(nodeDetail.Ip, nodeDetail.PcName);
                    }
                    catch { }
                }
            }

            List<Node> Nodes = await nodeService.GetListAsync();

            return mapper.Map<IEnumerable<NodeDTO>>(Nodes);
        }

        [HttpPost]
        [ProducesResponseType(typeof(NodeDTO), StatusCodes.Status200OK)]
        public async Task<NodeDTO> AddNode([FromBody] CreateNodeCommand command)
        {
            var node = await nodeService.AddAsync(command.Ip, command.MachineName);
            return mapper.Map<NodeDTO>(node);
        }

        [HttpPut]
        [ProducesResponseType(typeof(NodeDTO), StatusCodes.Status200OK)]
        public async Task<NodeDTO> UpdateNode([FromBody] UpdateNodeCommand command)
        {
            Node Node = await nodeService.UpdateAsync(command.Id, command.Ip, command.MachineName);
            return mapper.Map<NodeDTO>(Node);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{NodeId}")]
        public async Task DeleteNode([FromRoute] int NodeId)
        {
            await nodeService.RemoveAsync(NodeId);
        }
    }
}