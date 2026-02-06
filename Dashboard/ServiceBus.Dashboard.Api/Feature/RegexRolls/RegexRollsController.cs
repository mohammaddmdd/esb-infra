using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.RegexRolls.Models;
using System;
using ServiceBus.Dashboard.Api.SharedModel.Feature.RegexRolls.Command;

namespace ServiceBus.Dashboard.Api.Feature.RegexRolls
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RegexRollsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IRegexRollService regexRollService;
        private readonly ILogger<RegexRollsController> logger;
        private readonly IRegexRollExceptionFactory _regexRollExceptionFactory;

        public RegexRollsController(
            IRegexRollService RegexRollService,
            IMapper mapper,
            ILogger<RegexRollsController> logger,
            IRegexRollExceptionFactory regexRollExceptionFactory)
        {
            this.regexRollService = RegexRollService;
            this.mapper = mapper;
            this.logger = logger;
            _regexRollExceptionFactory = regexRollExceptionFactory;
        }

        [ProducesResponseType(typeof(IEnumerable<RegexRollDTO>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IEnumerable<RegexRollDTO>> GetRegexRolls()
        {
            List<RegexRoll> RegexRolls = await regexRollService.GetRegexRollListAsync();

            return mapper.Map<IEnumerable<RegexRollDTO>>(RegexRolls);
        }

        [ProducesResponseType(typeof(RegexRollDTO), StatusCodes.Status200OK)]
        [HttpGet("{RegexRollId}")]
        public async Task<RegexRollDTO> GetRegexRoll([FromRoute]Guid RegexRollId)
        {
            RegexRoll RegexRoll = await regexRollService.GetRegexRollWithDetailsAsync(RegexRollId);

            return mapper.Map<RegexRollDTO>(RegexRoll);
        }

        [HttpPost]
        [ProducesResponseType(typeof(RegexRollDTO), StatusCodes.Status200OK)]
        public async Task<RegexRollDTO> AddRegexRoll([FromBody] CreateRegexRollCommand command)
        {
            RegexRoll RegexRoll = mapper.Map<RegexRoll>(command);
            await regexRollService.AddRegexRollAsync(RegexRoll);
            //logger.AddRegexRoll(RegexRoll.Id);
            //logger.AddedRegexRollInfo(RegexRoll);

            return mapper.Map<RegexRollDTO>(RegexRoll);
        }


        [HttpPut]
        [ProducesResponseType(typeof(RegexRollDTO), StatusCodes.Status200OK)]
        public async Task<RegexRollDTO> UpdateRegexRoll([FromBody] UpdateRegexRollCommand command)
        {
            RegexRoll RegexRoll = await regexRollService.UpdateRegexRollAsync(command.Name, command.Guid, command.Pattern, command.Description);
            //logger.UpdateRegexRoll(RegexRoll.Id);
            //logger.UpdatedRegexRollInfo(RegexRoll);

            return mapper.Map<RegexRollDTO>(RegexRoll);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{RegexRollId}")]
        public async Task DeleteRegexRoll([FromRoute] Guid RegexRollId)
        {
            await regexRollService.DeleteRegexRollAsync(RegexRollId);
            //logger.DeleteRegexRoll(RegexRollId);
        }

    }
}