using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.StaticValues
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StaticValuesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IStaticValueService staticValueService;
        private readonly ILogger<StaticValuesController> logger;

        public StaticValuesController(
            IStaticValueService staticValueService,
            IMapper mapper,
            ILogger<StaticValuesController> logger)
        {
            this.staticValueService = staticValueService;
            this.mapper = mapper;
            this.logger = logger;
        }

        [ProducesResponseType(typeof(IEnumerable<StaticValueDTO>), StatusCodes.Status200OK)]
        [HttpGet()]
        
        public async Task<IEnumerable<StaticValueDTO>> GetStaticValues()
        {
            List<StaticValue> staticValues = await staticValueService.GetStaticValueListAsync();
            return mapper.Map<IEnumerable<StaticValueDTO>>(staticValues);
        }

        [ProducesResponseType(typeof(StaticValueDTO), StatusCodes.Status200OK)]
        [HttpGet("{tableName}/{id}/")]
        
        public async Task<IEnumerable<StaticValueDTO>> GetStaticValue([FromRoute]string tableName, [FromRoute] int id)
        {
            List<StaticValue> staticValues = await staticValueService.GetStaticValueWithTableNameAsync(tableName, id);
            return mapper.Map<IEnumerable<StaticValueDTO>>(staticValues);
        }

        [HttpPost]
        [ProducesResponseType(typeof(StaticValueDTO), StatusCodes.Status200OK)]
        
        public async Task<StaticValueDTO> AddStaticValue([FromBody] CreateStaticValueCommand command)
        {
            StaticValue staticValue = mapper.Map<StaticValue>(command);
            await staticValueService.AddStaticValueAsync(staticValue);
            return mapper.Map<StaticValueDTO>(staticValue);
        }


        [HttpPut("{tableName}/")]
        [ProducesResponseType(typeof(StaticValueDTO), StatusCodes.Status200OK)]
        
        public async Task<StaticValueDTO> UpdateStaticValue([FromRoute] string tableName, [FromBody] UpdateStaticValueCommand command)
        {
            StaticValue staticValueEdited = mapper.Map<StaticValue>(command);
            staticValueEdited.Id = command.Guid;
            StaticValue staticValue = await staticValueService.UpdateStaticValueAsync(tableName, staticValueEdited);
            return mapper.Map<StaticValueDTO>(staticValue);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{staticValueId}")]
        
        public async Task DeleteStaticValue([FromRoute] Guid staticValueId)
        {
            await staticValueService.DeleteStaticValueAsync(staticValueId);
        }

    }
}