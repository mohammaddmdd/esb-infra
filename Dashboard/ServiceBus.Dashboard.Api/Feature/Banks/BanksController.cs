using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Dashboard.Feature.Banks.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Dashboard.Feature.Banks
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class BanksController : DashboardApiController
	{
		private readonly IBankService bankService;
		private readonly IMapper mapper;
		private readonly ILogger<BanksController> logger;

		public BanksController(IMapper mapper, IBankService bankService, ILogger<BanksController> logger,
		   IHttpContextAccessor httpContextAccessor,
			IRoleService roleService,
			ICurrentUser currentUser,
			DeploymentOption deploymentOption) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
		{
			this.bankService = bankService;
			this.mapper = mapper;
			this.logger = logger;
		}

		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<BankDTO>), StatusCodes.Status200OK)]

		public async Task<IEnumerable<BankDTO>> GetBanks()
		{
			var s = GetCurrentUserId();

			var banks = await bankService.GetBanksAsync();
			return mapper.Map<IEnumerable<BankDTO>>(banks);
		}

	}
}