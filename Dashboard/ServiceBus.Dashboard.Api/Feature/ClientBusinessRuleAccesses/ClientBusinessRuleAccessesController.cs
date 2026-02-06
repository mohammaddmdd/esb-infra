using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientBusinessRuleAccesses.Commands;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Feature.ClientBusinessRuleAccesses.Models;
using ServiceBus.Dashboard.Feature.Clients.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ServiceBus.Dashboard.Api.Feature.ClientBusinessRuleAccesses
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientBusinessRuleAccessesController : ControllerBase
    {

        private readonly IClientBusinessRuleAccessService clientBusinessRuleAccessService;
        private readonly IMapper mapper;
        private readonly ILogger<ClientBusinessRuleAccessesController> logger;

        public ClientBusinessRuleAccessesController(IMapper mapper, 
            IClientBusinessRuleAccessService clientBusinessRuleAccessService, 
            ILogger<ClientBusinessRuleAccessesController> logger) 
        {
            this.clientBusinessRuleAccessService = clientBusinessRuleAccessService;
            this.mapper = mapper;
            this.logger = logger;
        }



        [HttpGet("{parentId}")]
        [ProducesResponseType(typeof(IEnumerable<ClientDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ClientBusinessRuleAccessDTO>> GetClientBusinessRuleAccess([FromRoute] int parentId)
        {
            List<ClientBusinessRuleAccess> clientBusinessRuleAccesses = await clientBusinessRuleAccessService.GetClientBusinessRuleAccessListAsync(parentId);
            return mapper.Map<IEnumerable<ClientBusinessRuleAccessDTO>>(clientBusinessRuleAccesses);
        }


        [HttpPost]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ClientBusinessRuleAccess> AddClientBusinessRuleAccessAsync([FromBody] CreateClientBusinessRuleAccessCommand command)
        {
            var createdModel = mapper.Map<ClientBusinessRuleAccess>(command);
            return await clientBusinessRuleAccessService.AddClientBusinessRuleAccessAsync(createdModel);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ClientBusinessRuleAccessDTO), StatusCodes.Status200OK)]

        public async Task<ClientBusinessRuleAccessDTO> UpdateEventBusTopic([FromBody] UpdateClientBusinessRuleAccessCommand command)
        {
            ClientBusinessRuleAccess clientBusinessRuleAccessUpdate = mapper.Map<ClientBusinessRuleAccess>(command);
            ClientBusinessRuleAccess clientBusinessRuleAccess = await clientBusinessRuleAccessService.UpdateClientBusinessRuleAccessAsync(clientBusinessRuleAccessUpdate);
            return mapper.Map<ClientBusinessRuleAccessDTO>(clientBusinessRuleAccess);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{Id}")]
        public async Task DeleteClientBusinessRuleAccess([FromRoute] Guid Id)
        {
            await clientBusinessRuleAccessService.DeleteClientBusinessRuleAccessAsync(Id);
        }


    }
}
