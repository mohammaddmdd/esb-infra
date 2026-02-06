using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands;
using ServiceBus.Dashboard.Feature.Customers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Feature.ClientInfoServiceMappings.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoServiceMappings.Commands;
using System.Linq;
using System.Collections;

namespace ServiceBus.ApiGateway.Dashboard.Feature.ClientInfoServiceMappings
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientInfoServiceMappingsController : ControllerBase
    {
        private readonly IClientInfoServiceMappingService clientInfoServiceMappingService;
        private readonly IMapper mapper;
        private readonly ILogger<ClientInfoServiceMappingsController> logger;

        public ClientInfoServiceMappingsController(IMapper mapper, IClientInfoServiceMappingService clientInfoServiceMappingService, ILogger<ClientInfoServiceMappingsController> logger)
        {
            this.clientInfoServiceMappingService = clientInfoServiceMappingService;
            this.mapper = mapper;
            this.logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClientInfoServiceMappingDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<ClientInfoServiceMappingDTO>> GetClientInfoServiceMappings()
        {
            var clientInfoServiceMappings = await clientInfoServiceMappingService.GetClientInfoServiceMappingsAsync();
            return mapper.Map<IEnumerable<ClientInfoServiceMappingDTO>>(clientInfoServiceMappings);

        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{clientInfoServiceMappingId}")]

        public async Task DeleteClientInfoServiceMapping([FromRoute] int clientInfoServiceMappingId)
        {
            await clientInfoServiceMappingService.DeleteClientInfoServiceMappingAsync(clientInfoServiceMappingId);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClientInfoServiceMappingDTO), StatusCodes.Status200OK)]

        public async Task<ClientInfoServiceMappingDTO> CreateClientInfoServiceMapping([FromBody] CreateClientInfoServiceMappingCommand command)
        {
            ClientInfoServiceMapping clientInfoServiceMapping = mapper.Map<ClientInfoServiceMapping>(command);

            await clientInfoServiceMappingService.AddClientInfoServiceMappingAsync(clientInfoServiceMapping);
            return mapper.Map<ClientInfoServiceMappingDTO>(clientInfoServiceMapping);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ClientInfoServiceMappingDTO), StatusCodes.Status200OK)]

        public async Task<ClientInfoServiceMappingDTO> UpdateClientInfoServiceMapping([FromBody] UpdateClientInfoServiceMappingCommand command)
        {
            ClientInfoServiceMapping clientInfoServiceMapping = await clientInfoServiceMappingService.UpdateClientInfoServiceMapping(command.Id, command.ClientInfoServiceId);
            return mapper.Map<ClientInfoServiceMappingDTO>(clientInfoServiceMapping);
        }

    }
}