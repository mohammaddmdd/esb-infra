using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.Dashboard.Api.SharedModel.Feature.QueueExecutorZone.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.QueueExecutorZone.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.QueueExecutorZone
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QueueExecutorZoneController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IQueueExecutorZoneService executorZoneService;

        public QueueExecutorZoneController(
            IMapper mapper,
            IQueueExecutorZoneService queueExecutorZoneService)
        {
            this.mapper = mapper;
            this.executorZoneService = queueExecutorZoneService;
        }

        [HttpGet]
        public async Task<List<QueueExecutorZoneDto>> GetAll()
        {
            var entity = await executorZoneService.GetListAsync();
            return mapper.Map<List<QueueExecutorZoneDto>>(entity);
        }

        [HttpPost]
        public async Task<QueueExecutorZoneDto> Create([FromBody] CreateQueueExecutorZone command)
        {
            var entity = await executorZoneService.AddAsync(command.QueueName);
            return mapper.Map<QueueExecutorZoneDto>(entity);
        }

        [HttpPut("{id}")]
        public async Task<QueueExecutorZoneDto> Update([FromRoute] int id, [FromBody] CreateQueueExecutorZone command)
        {
            var entity = await executorZoneService.UpdateAsync(id, command.QueueName);
            return mapper.Map<QueueExecutorZoneDto>(entity);
        }

        [HttpDelete("{id}")]
        public async Task Delete([FromRoute] int id)
        {
            await executorZoneService.RemoveAsync(id);
        }
    }
}
