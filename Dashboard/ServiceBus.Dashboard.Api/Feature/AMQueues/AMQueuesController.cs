using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.Zookeeper;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.AMQueues
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class AMQueuesController : ControllerBase
	{
		private readonly IMapper mapper;
		private readonly IAMQueueService aMQueueService;
		private readonly ILogger<AMQueuesController> logger;
		private readonly INodeService _nodeService;
		public AMQueuesController(
			IAMQueueService aMQueueService,
			IMapper mapper,
			ILogger<AMQueuesController> logger,
			INodeService nodeService)
		{
			this.aMQueueService = aMQueueService;
			this.mapper = mapper;
			this.logger = logger;
			_nodeService = nodeService;
		}

		[ProducesResponseType(typeof(IEnumerable<AMQueueDTO>), StatusCodes.Status200OK)]
		[HttpGet()]

		public async Task<IEnumerable<AMQueueDTO>> GetAMQueues()
		{
			List<AMQueue> aMQueues = await aMQueueService.GetAMQueueListAsync();
			return mapper.Map<IEnumerable<AMQueueDTO>>(aMQueues);
		}


		[HttpPost]
		[ProducesResponseType(typeof(AMQueueDTO), StatusCodes.Status200OK)]
		public async Task<AMQueueDTO> AddAMQueue([FromBody] CreateAMQueueCommand command)
		{
			AMQueue aMQueue = mapper.Map<AMQueue>(command);
			await aMQueueService.AddAMQueueAsync(aMQueue);
			return mapper.Map<AMQueueDTO>(aMQueue);
		}


		[HttpPut]
		[ProducesResponseType(typeof(AMQueueDTO), StatusCodes.Status200OK)]

		public async Task<AMQueueDTO> UpdateAMQueue([FromBody] UpdateAMQueueCommand command)
		{
			AMQueue aMQueueEdited = mapper.Map<AMQueue>(command);
			aMQueueEdited.Id = command.Guid;
			AMQueue aMQueue = await aMQueueService.UpdateAMQueueAsync(aMQueueEdited);
			return mapper.Map<AMQueueDTO>(aMQueue);
		}

		[HttpPut("BulkUpdateEnabledField")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]

		public async Task<bool> BulkUpdateEnabledField([FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
		{
            return await aMQueueService.BulkUpdateEnabledAsync(command.Ids, command.Enabled, cancellationToken);
		}

		[ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{aMQueueId}")]
        public async Task DeleteAMQueue([FromRoute] Guid aMQueueId)
        {
            await aMQueueService.DeleteAMQueueAsync(aMQueueId);
        }


		[ProducesResponseType(StatusCodes.Status200OK)]
		[HttpPost("Nodes/{aMQueueId}")]
		public async Task AddNodes([FromRoute] Guid aMQueueId, [FromBody] IEnumerable<int> nodes)
		{
			await _nodeService.AddAMQueueNodeAsync(aMQueueId, nodes);
		}

		[ProducesResponseType(typeof(int[]), StatusCodes.Status200OK)]
		[HttpGet("Nodes/{aMQueueId}")]
		public async Task<int[]> GetNodes([FromRoute] Guid aMQueueId)
		{
			return await _nodeService.GetNodeListAsync(aMQueueId);
		}

		[HttpPost("ImportQueuesToZookeeper")]
		public async Task<IActionResult> ImportQueuesToZookeeper([FromHeader] string zookeeperUrl, [FromHeader] bool dbsave = false)
		{
			List<AMQueue> aMQueues = await aMQueueService.GetAMQueueListAsync();
			//var queues = mapper.Map<IEnumerable<AMQueueDTO>>(aMQueues);

			var client = new ZooKeeperClient(zookeeperUrl, 999999);
			foreach (var queue in aMQueues)
			{
				if (!string.IsNullOrWhiteSpace(queue.InEndPointAddress))
				{
					var addr = queue.InEndPointAddress.Split('?')[0];
					var ips = addr.ToLower().Replace("failover:", "").Replace("(", "").Replace(")", "").Replace("tcp://", "").Replace(".", "-").Replace(":", "_");
					client.SavePathValue($"/IOQueues/{ips}/Url", queue.InEndPointAddress, overrride: true);
					client.SavePathValue($"/IOQueues/{ips}/Username", queue.InUserName, overrride: true);
					client.SavePathValue($"/IOQueues/{ips}/Password", queue.InPassword, overrride: true);

					queue.InEndPointAddress = $"{ips}";
					queue.InUserName = null;
					queue.InPassword = null;
				}

				if (!string.IsNullOrWhiteSpace(queue.OutEndPointAddress))
				{
					var addr = queue.OutEndPointAddress.Split('?')[0];
					var ips = addr.ToLower().Replace("failover:", "").Replace("(", "").Replace(")", "").Replace("tcp://", "").Replace(".", "-").Replace(":", "_");
					client.SavePathValue($"/IOQueues/{ips}/Url", queue.OutEndPointAddress, overrride: true);
					client.SavePathValue($"/IOQueues/{ips}/Username", queue.OutUserName, overrride: true);
					client.SavePathValue($"/IOQueues/{ips}/Password", queue.OutPassword, overrride: true);

					queue.OutEndPointAddress = $"{ips}";
					queue.OutUserName = null;
					queue.OutPassword = null;
				}

				if (dbsave)
					await aMQueueService.UpdateAMQueueAsync(queue);
			}

			return Ok();
		}
	}
}