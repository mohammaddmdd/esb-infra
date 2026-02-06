using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Feature.ClientInfoAccesses.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoAccesses.Commands;
using System.Linq;

namespace ServiceBus.ApiGateway.Dashboard.Feature.ClientInfoAccesses
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientInfoAccessesController : ControllerBase
    {
		#region properties & constructors
		private readonly IClientInfoAccessService clientInfoAccessService;
        private readonly IMapper mapper;
        private readonly ILogger<ClientInfoAccessesController> logger;

        public ClientInfoAccessesController(IMapper mapper, IClientInfoAccessService clientInfoAccessService, ILogger<ClientInfoAccessesController> logger)
        {
            this.clientInfoAccessService = clientInfoAccessService;
            this.mapper = mapper;
            this.logger = logger;
        }

		#endregion

		[HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClientInfoAccessDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<ClientInfoAccessDTO>> GetClientInfoAccesses()
        {
            var clientInfoAccesses = await clientInfoAccessService.GetClientInfoAccessesAsync();
            return mapper.Map<IEnumerable<ClientInfoAccessDTO>>(clientInfoAccesses);
        }

		[HttpGet("{clientInfoAccessId}")]
		[ProducesResponseType(typeof(ClientInfoAccessDTO), StatusCodes.Status200OK)]

		public async Task<ClientInfoAccessDTO> GetClientInfoAccesses([FromRoute] int clientInfoAccessId)
		{
			var clientInfoAccess = await clientInfoAccessService.GetClientInfoAccessAsync(clientInfoAccessId);
			return mapper.Map<ClientInfoAccessDTO>(clientInfoAccess);
		}


		[ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("ClientInfoAccessesDelete")]

        public async Task DeleteClientInfoAccess([FromBody] IEnumerable<int> clientInfoAccessId)
        {
            await clientInfoAccessService.DeleteClientInfoAccessAsync(clientInfoAccessId);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClientInfoAccessDTO), StatusCodes.Status200OK)]

        public async Task<IEnumerable<ClientInfoAccessDTO>> CreateClientInfoAccess([FromBody] IEnumerable<CreateClientInfoAccessCommand> command)
        {
            List<ClientInfoAccess> clientInfoAccesses = new List<ClientInfoAccess>();
            clientInfoAccesses.AddRange(command.Select(m => mapper.Map<ClientInfoAccess>(m)).ToList());

            await clientInfoAccessService.AddClientInfoAccessAsync(clientInfoAccesses);
            return clientInfoAccesses.Select(m => mapper.Map<ClientInfoAccessDTO>(m));
        }

        [HttpPut]
        [ProducesResponseType(typeof(ClientInfoAccessDTO), StatusCodes.Status200OK)]

        public async Task<ClientInfoAccessDTO> UpdateClientInfoAccess([FromBody] UpdateClientInfoAccessCommand command)
        {
            ClientInfoAccess clientInfoAccessUpdate = mapper.Map<ClientInfoAccess>(command);
            ClientInfoAccess clientInfoAccess = await clientInfoAccessService.UpdateClientInfoAccess(clientInfoAccessUpdate);
            return mapper.Map<ClientInfoAccessDTO>(clientInfoAccess);
        }


		///
		///dashboard version 2
        ///

		[HttpGet("V2/{clientInfoAccessId}")]
		[ProducesResponseType(typeof(ClientInfoAccessDTOV2), StatusCodes.Status200OK)]

		public async Task<ClientInfoAccessDTOV2> GetClientInfoAccessesV2([FromRoute] int clientInfoAccessId)
		{
			return await clientInfoAccessService.GetClientInfoAccessV2Async(clientInfoAccessId);

		}

		[HttpPut("V2")]
		[ProducesResponseType(typeof(ClientInfoAccessDTO), StatusCodes.Status200OK)]

		public async Task<ClientInfoAccessDTO> UpdateClientInfoAccessV2([FromBody] UpdateClientInfoAccessV2Command command)
		{
			var clientInfoAccessUpdate = mapper.Map<ClientInfoAccess>(command);
			var clientInfoAccess = await clientInfoAccessService.UpdateClientInfoAccessV2Async(clientInfoAccessUpdate);
			return mapper.Map<ClientInfoAccessDTO>(clientInfoAccess);
		}

	}
}