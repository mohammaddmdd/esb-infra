using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Commands;
using ServiceBus.Dashboard.Feature.Clients.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Core.Business.Options;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Net.Http;
using System;
using ServiceBus.ApiGateway.Business.RequestHandler;
using System.Text;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Model;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Models;
using Microsoft.AspNetCore.OData.Query;
using ClientIpModel = ServiceBus.ApiGateway.Core.Business.DashboardModels.ClientIpModel;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;

namespace ServiceBus.Dashboard.Api.Feature.Clients
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class ClientsController : ControllerBase
	{

		private readonly IClientService clientService;
		private readonly IMapper mapper;
		private readonly ILogger<ClientsController> logger;
		private readonly OAuthSettingOption oAuthSettingOption;
		//private readonly IHttpClientFactory _httpClientFactory;
		private readonly IGlobalRequestManager globalRequestManager;

		public ClientsController(IMapper mapper, IClientService clientService, ILogger<ClientsController> logger, OAuthSettingOption oAuthSettingOption, IGlobalRequestManager globalRequestManager)
		{
			this.clientService = clientService;
			this.mapper = mapper;
			this.logger = logger;
			this.oAuthSettingOption = oAuthSettingOption;
			this.globalRequestManager = globalRequestManager;
		}

		//[HttpGet]
		//[ProducesResponseType(typeof(IEnumerable<ClientDTO>), StatusCodes.Status200OK)]
		//public async Task<IEnumerable<ClientDTO>> GetClients([FromQuery] GetClientsCommand command)
		//{
		//    List<Client> clients = await clientService.GetClientListAsync(command.CustomerId, command.ApiKey, command.ClientName);

		//    return mapper.Map<IEnumerable<ClientDTO>>(clients);
		//}


		//static int Counter = 0;
		[HttpGet("GetClients")]
		[ApiExplorerSettings(IgnoreApi = true)]
		[ProducesResponseType(typeof(MyPageResult), StatusCodes.Status200OK)]
		public async Task<MyPageResult> GetClients([FromQuery] GetClientsCommand command, ODataQueryOptions<Client> options)
		{
			List<Client> result = new List<Client>();
			long total = 0;

			try
			{
				var clients = clientService.GetPagedClients(command.CustomerId, command.ApiKey, command.ClientName);
				result = (options.ApplyTo(clients) as IQueryable<Client>).ToList();

				total = result.Count();

				if (command.FetchTotal != null && command.FetchTotal.Value)
				{
					//total = options.Filter == null ? clients.Count() : ((IEnumerable<Client>)options.Filter.ApplyTo(clients, new ODataQuerySettings())).Count();
					total = (long)(options.Count?.GetEntityCount(options.Filter?.ApplyTo(clients, new ODataQuerySettings()) ?? clients));
				}
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "");
				//throw;
			}

			var myPageResult = new MyPageResult()
			{
				Items = mapper.Map<IEnumerable<ClientDTO>>(result),
				Total = total,
			};
			return myPageResult;

		}

		[HttpGet("GetClientsV2")]
		[ApiExplorerSettings(IgnoreApi = true)]
		[ProducesResponseType(typeof(MyPageResult), StatusCodes.Status200OK)]
		public async Task<GridPageResult<ClientDTO>> GetClientsV2([FromQuery] GridRequestModel request, CancellationToken cancellationToken)
		{
			var response = await clientService.GetClientsAsync(request, cancellationToken);

			return new()
			{
				TotalCount = response.TotalCount,
				Items = mapper.Map<IList<ClientDTO>>(response.Items)
			};
		}

		[HttpGet("{clientId}")]
		[ProducesResponseType(typeof(ClientDTO), StatusCodes.Status200OK)]
		public async Task<ClientDTO> GetClient([FromRoute] int clientId)
		{
			Client client = await clientService.GetClientByIdAsync(clientId);

			return mapper.Map<ClientDTO>(client);
		}

		[HttpPut("{clientId}")]
		[ProducesResponseType(typeof(ClientDTO), StatusCodes.Status200OK)]
		public async Task<ClientDTO> UpdateClient([FromRoute] int clientId, [FromBody] UpdateClientCommand command)
		{
			ClientUpdateModel clientUpdateModel = mapper.Map<ClientUpdateModel>(command);
			clientUpdateModel.Id = clientId;
			Client client = await clientService.UpdateClient(clientUpdateModel);
			logger.UpdateClient(clientId);
			logger.UpdatedClientInfo(client);

			return mapper.Map<ClientDTO>(client);
		}

		[ProducesResponseType(StatusCodes.Status200OK)]
		[HttpDelete("{clientId}")]
		public async Task DeleteClient([FromRoute] int clientId)
		{
			await clientService.DeleteClientAsync(clientId);
			logger.DeleteClient(clientId);
		}

		[HttpGet, Route("GetClientIp/{clientId}")]
		[ProducesResponseType(typeof(IEnumerable<ClientIpDTO>), StatusCodes.Status200OK)]
		public async Task<IEnumerable<ClientIpDTO>> GetClientIp([FromRoute] int clientId)
		{
			List<ClientIp> list = await clientService.GetClientIpAsync(clientId);
			return mapper.Map<IEnumerable<ClientIpDTO>>(list);
		}

		[HttpPut, Route("AddClientIp")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> AddClientIp([FromBody] ClientIpAddCommand command)
		{
			var createdModel = mapper.Map<AddRangeClientIpModel>(command);
			return await clientService.AddRangeClientIpAsync(createdModel);
		}

		[HttpPut, Route("UpdateClientIp")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> UpdateClientIp([FromBody] ClientIpCommand command)
		{
			var createdModel = mapper.Map<ClientIpModel>(command);
			return await clientService.UpdateClientIpAsync(createdModel);
		}

		[HttpPost, Route("DeleteClientIp")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> DeleteClientIp([FromBody] IEnumerable<ClientIpCommand> command)
		{
			var createdModel = mapper.Map<IEnumerable<ClientIpModel>>(command);
			return await clientService.DeleteClientIpAsync(createdModel);
		}

		[HttpGet, Route("GetClientAccount/{clientId}")]
		[ProducesResponseType(typeof(IEnumerable<ClientAccountDto>), StatusCodes.Status200OK)]
		public async Task<IEnumerable<ClientAccountDto>> GetClientAccounts([FromRoute] int clientId)
		{
			var clientAccounts = await clientService.GetClientAccounts(clientId);
			return mapper.Map<IEnumerable<ClientAccountDto>>(clientAccounts);
		}

		[HttpPost, Route("AddClientAccount")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> AddClientAccount([FromBody] ClientAccountCommand command)
		{
			var addModel = mapper.Map<ApiGateway.Core.Business.DashboardModels.ClientAccountModel>(command);
			return await clientService.AddClientAccountAsync(addModel);
		}

		[HttpPut, Route("UpdateClientAccount/{clientAccountId}")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> UpdateClientAccount([FromRoute] int clientAccountId, [FromBody] ClientAccountCommand command)
		{
			var addModel = mapper.Map<ApiGateway.Core.Business.DashboardModels.ClientAccountModel>(command);
			addModel.Id = clientAccountId;
			return await clientService.UpdateClientAccountAsync(addModel);
		}

		[HttpPut("{customerId}/BulkUpdateEnabledField")]
		[HttpPut("BulkUpdateEnabledField")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> BulkUpdateModulesEnabledField([FromRoute] int? customerId, [FromBody] BulkUpdateEnabledFieldCommand<int> command, CancellationToken cancellationToken)
		{
			return await clientService.BulkUpdateEnabledFieldAsync(customerId, command.Ids, command.Enabled, cancellationToken);
		}

		[HttpDelete, Route("DeleteClientAccount/{clientAccountId}")]
		[ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
		public async Task<bool> DeleteClientAccount([FromRoute] int clientAccountId)
		{
			return await clientService.DeleteClientAccountAsync(clientAccountId);
		}

	}
}
