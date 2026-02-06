using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.EventBusTopics.Commands;
using ServiceBus.Dashboard.Feature.EventBusTopics.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Dashboard.Feature.EventBusTopics
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EventBusTopicsController : ControllerBase
    {
        private readonly IEventBusTopicService eventBusTopicService;
        private readonly IMapper mapper;
        private readonly ILogger<EventBusTopicsController> logger;
        private readonly IEventBusTopicExceptionFactory eventBusTopicExceptionFactory;

        public EventBusTopicsController(IMapper mapper, IEventBusTopicService eventBusTopicService, ILogger<EventBusTopicsController> logger,
            IEventBusTopicExceptionFactory eventBusTopicExceptionFactory)
        {
            this.eventBusTopicService = eventBusTopicService;
            this.mapper = mapper;
            this.logger = logger;
            this.eventBusTopicExceptionFactory = eventBusTopicExceptionFactory;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EventBusTopicDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<EventBusTopicDTO>> GetEventBusTopics()
        {
            var eventBusTopics = await eventBusTopicService.GetEventBusTopicsAsync();
            return mapper.Map<IEnumerable<EventBusTopicDTO>>(eventBusTopics);
        }

        [HttpGet("{eventBusTopicId}")]
        [ProducesResponseType(typeof(EventBusTopicDTO), StatusCodes.Status200OK)]

        public async Task<EventBusTopicDTO> GetEventBusTopics([FromRoute] Guid eventBusTopicId)
        {
            var eventBusTopic = await eventBusTopicService.GetEventBusTopicAsync(eventBusTopicId);
            return mapper.Map<EventBusTopicDTO>(eventBusTopic);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{eventBusTopicId}")]

        public async Task DeleteEventBusTopic([FromRoute] Guid eventBusTopicId)
        {
            await eventBusTopicService.DeleteEventBusTopicAsync(eventBusTopicId);
        }

        [HttpPost]
        [ProducesResponseType(typeof(EventBusTopicDTO), StatusCodes.Status200OK)]

        public async Task<EventBusTopicDTO> CreateEventBusTopic([FromBody] CreateEventBusTopicCommand command)
        {
            EventBusTopic eventBusTopic = mapper.Map<EventBusTopic>(command);
            await eventBusTopicService.AddEventBusTopicAsync(eventBusTopic);
            return mapper.Map<EventBusTopicDTO>(eventBusTopic);
        }

        [HttpPut]
        [ProducesResponseType(typeof(EventBusTopicDTO), StatusCodes.Status200OK)]

        public async Task<EventBusTopicDTO> UpdateEventBusTopic([FromBody] UpdateEventBusTopicCommand command)
        {
            EventBusTopic eventBusTopicUpdate = mapper.Map<EventBusTopic>(command);
            EventBusTopic eventBusTopic = await eventBusTopicService.UpdateEventBusTopicAsync(eventBusTopicUpdate);
            return mapper.Map<EventBusTopicDTO>(eventBusTopic);
        }


        [HttpGet("EventBusTopicModuleApi/{eventBusTopicModuleApiId}")]
        [ProducesResponseType(typeof(EventBusTopicModuleApiDTO), StatusCodes.Status200OK)]
        public async Task<EventBusTopicModuleApiDTO> GetEventBusTopicModuleApi([FromRoute] Guid eventBusTopicModuleApiId)
        {
            var eventBusTopicModuleApiDTO = await eventBusTopicService.GetEventBusTopicModuleApiAsync(eventBusTopicModuleApiId);
            return mapper.Map<EventBusTopicModuleApiDTO>(eventBusTopicModuleApiDTO);
        }


        [ProducesResponseType(typeof(IEnumerable<EventBusTopicModuleApiDTO>), StatusCodes.Status200OK)]
        [HttpGet("EventBusTopicModuleApi/{eventBusTopicId}/EventBusTopic")]
        public async Task<IEnumerable<EventBusTopicModuleApiDTO>> GetEventBusTopicModuleApis([FromRoute] Guid eventBusTopicId)
        {
            List<EventBusTopicModuleApi> eventBusTopicModuleApis = await eventBusTopicService.GetEventBusTopicModuleApisAsync(eventBusTopicId);

            return mapper.Map<IEnumerable<EventBusTopicModuleApiDTO>>(eventBusTopicModuleApis);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("EventBusTopicModuleApi/{eventBusTopicModuleApiId}")]

        public async Task DeleteEventBusTopicModuleApi([FromRoute] Guid eventBusTopicModuleApiId)
        {
            await eventBusTopicService.DeleteEventBusTopicModuleApiAsync(eventBusTopicModuleApiId);
        }

        [HttpPost("EventBusTopicModuleApi/")]
        [ProducesResponseType(typeof(EventBusTopicModuleApiDTO), StatusCodes.Status200OK)]

        public async Task<EventBusTopicModuleApiDTO> AddEventBusTopicModuleApi([FromBody] CreateEventBusTopicModuleApiCommand command)
        {

            EventBusTopicModuleApiCreateModel eventBusTopicModuleApiCreateModel = mapper.Map<EventBusTopicModuleApiCreateModel>(command);

            EventBusTopicModuleApi eventBusTopicModuleApi = await eventBusTopicService.AddEventBusTopicModuleApiAsync(eventBusTopicModuleApiCreateModel);
            return mapper.Map<EventBusTopicModuleApiDTO>(eventBusTopicModuleApi);

        }

        [HttpPut("EventBusTopicModuleApi/")]
        [ProducesResponseType(typeof(EventBusTopicModuleApiDTO), StatusCodes.Status200OK)]

        public async Task<EventBusTopicModuleApiDTO> UpdateEventBusTopicModuleApi([FromBody] UpdateEventBusTopicModuleApiCommand command)
        {
            EventBusTopicModuleApi eventBusTopicModuleApiUpdate = mapper.Map<EventBusTopicModuleApi>(command);
            EventBusTopicModuleApi eventBusTopicModuleApi = await eventBusTopicService.UpdateEventBusTopicModuleApiAsync(eventBusTopicModuleApiUpdate);
            return mapper.Map<EventBusTopicModuleApiDTO>(eventBusTopicModuleApi);
        }


    }
}