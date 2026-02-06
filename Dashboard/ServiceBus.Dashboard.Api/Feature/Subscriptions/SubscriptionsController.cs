using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;

namespace ServiceBus.Dashboard.Api.Feature.Subscriptions
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionsController
    {
        private readonly IMapper mapper;
        private readonly ISubscriptionService subscriptionService;
        private readonly IModuleService moduleService;
        private readonly ILogger<SubscriptionsController> logger;

        public SubscriptionsController(IMapper mapper, ISubscriptionService subscriptionService, IModuleService moduleService, ILogger<SubscriptionsController> logger)
        {
            this.subscriptionService = subscriptionService;
            this.mapper = mapper;
            this.moduleService = moduleService;
            this.logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SubscriptionDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<SubscriptionDTO>> GetSubscriptions([FromQuery] int? clientId)
        {
            List<Subscription> subscriptions = await subscriptionService.GetSubscriptionListAsync(clientId);

            return mapper.Map<IEnumerable<SubscriptionDTO>>(subscriptions);
        }

        [HttpPost]
        [ProducesResponseType(typeof(SubscriptionDTO), StatusCodes.Status200OK)]

        public async Task<SubscriptionDTO> CreateSubscription([FromBody] CreateSubscriptionCommand command)
        {
            Subscription subscription = await subscriptionService.CreateSubscriptionAsync(command.ModuleId, command.ClientId, command.IsActive);
            logger.AddSubscription(subscription.Id);
            logger.AddedSubscriptionInfo(subscription);
            return mapper.Map<SubscriptionDTO>(subscription);
        }

        [HttpPut]
        [ProducesResponseType(typeof(SubscriptionDTO), StatusCodes.Status200OK)]

        public async Task<SubscriptionDTO> UpdateSubscription([FromBody] UpdateSubscriptionCommand command)
        {
            Subscription subscription = await subscriptionService.UpdateSubscriptionAsync(command.SubscriptionId, command.IsActive);
            logger.UpdateSubscription(subscription.Id);
            logger.UpdatedSubscriptionInfo(subscription);
            return mapper.Map<SubscriptionDTO>(subscription);
        }

        [HttpPut("BulkUpdateEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]

        public async Task<bool> BulkUpdateEnabledField([FromBody] BulkUpdateEnabledFieldCommand<int> command, CancellationToken cancellationToken)
        {
            return await subscriptionService.BulkUpdateEnabledAsync(command.Ids, command.Enabled, cancellationToken);
        }

        [HttpGet("{subscriptionId}")]
        [ProducesResponseType(typeof(SubscriptionDTO), StatusCodes.Status200OK)]

        public async Task<SubscriptionDTO> GetSubscription([FromRoute] int subscriptionId)
        {
            Subscription subscription = await subscriptionService.GetSubscriptionByIdAsync(subscriptionId);
            return mapper.Map<SubscriptionDTO>(subscription);
        }

        [HttpGet("{subscriptionId}/apis")]
        [ProducesResponseType(typeof(List<SubscriptionApiSelectDTO>), StatusCodes.Status200OK)]

        public async Task<List<SubscriptionApiSelectDTO>> GetSubscriptionApis([FromRoute] int subscriptionId)
		{
			return await GetSubscriptionApisInternal(subscriptionId);
		}

		[HttpGet("{subscriptionId}/apisv2")]
		[ProducesResponseType(typeof(List<SubscriptionApiSelectDTO>), StatusCodes.Status200OK)]

		public async Task<List<SubscriptionApiSelectDTO>> GetSubscriptionApisV2([FromRoute] int subscriptionId)
		{
			var subscriptionApiSelectList = await GetSubscriptionApisInternal(subscriptionId);

            foreach (var api in subscriptionApiSelectList)
            {
                if (api.SubscriptionApi == null)
                    api.SubscriptionApi = new();
            }

			return subscriptionApiSelectList;
		}

		[HttpPut("{subscriptionId}/apis")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateSubscriptionApis([FromRoute] int subscriptionId, [FromBody] UpdateSubscriptionApisCommand command)
        {
            List<SubscriptionApiAddModel> add = mapper.Map<List<SubscriptionApiAddModel>>(command.AddSubscriptionApis);
            List<SubscriptionApiUpdateModel> update = mapper.Map<List<SubscriptionApiUpdateModel>>(command.UpdateSubscriptionApis);

            await subscriptionService.UpdateSubscriptionApisAsync(subscriptionId, add, update);
            logger.UpdateSubscriptionApi(subscriptionId);
            logger.UpdatedSubscriptionApiInfo(update);
            logger.AddedSubscriptionApiInfo(add);

            var endpoints = await GetSubscriptionEndpoints(subscriptionId);

            if (endpoints.Count == 0)
            {
                var sub = await subscriptionService.GetSubscriptionByIdAsync(subscriptionId);
                var moduleEPs = await moduleService.GetModuleEndPointListAsync(sub.ModuleId);

                await moduleService.AddModuleEndpointAsync(new ModuleEndPoint
                {
                    ModuleId = sub.ModuleId,
                    SSLPolicy = ApiGateway.Core.Business.Enums.ModuleEndpointSSLPolicy.NoCertificate,
                    Url = "http://127.0.0.1"
                });

                endpoints = await GetSubscriptionEndpoints(subscriptionId);
            }

            await UpdateSubscriptionEndpoints(subscriptionId, new UpdateSubscriptionEndpointsCommand
            {
                AddSubscriptionEndpoints = endpoints.Where(m => m.SubscriptionEndpoint is null).Select(m => new SubscriptionEndpointAddDTO
                {
                    ModuleEndpointId = m.ModuleEndpoint.Id,
                    Order = 1,
                    Weight = 1
                }).ToList(),
                UpdateSubscriptionEndpoints = endpoints.Where(m => m.SubscriptionEndpoint is not null).Select(m => new SubscriptionEndpointUpdateDTO
                {
                    IsActive = true,
                    SubscriptionEndpointId = m.SubscriptionEndpoint.SubscriptionEndpointId,
                    Order = 1,
                    Weight = 1
                }).ToList()
            });
        }

		[HttpGet("{subscriptionId}/endpoints")]
        [ProducesResponseType(typeof(List<SubscriptionEndpointSelectDTO>), StatusCodes.Status200OK)]

        public async Task<List<SubscriptionEndpointSelectDTO>> GetSubscriptionEndpoints([FromRoute] int subscriptionId)
		{
			return await GetSubscriptionEndpointsInternal(subscriptionId);
		}

		[HttpGet("{subscriptionId}/endpointsv2")]
		[ProducesResponseType(typeof(List<SubscriptionEndpointSelectDTO>), StatusCodes.Status200OK)]

		public async Task<List<SubscriptionEndpointSelectDTO>> GetSubscriptionEndpointsV2([FromRoute] int subscriptionId)
		{
			var apis = await GetSubscriptionEndpointsInternal(subscriptionId);

			foreach (var item in apis)
			{
				if (item.SubscriptionEndpoint == null)
				{
					item.SubscriptionEndpoint = new();
				}
			}

			return apis;
		}

		[HttpPut("{subscriptionId}/endpoints")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateSubscriptionEndpoints([FromRoute] int subscriptionId, [FromBody] UpdateSubscriptionEndpointsCommand command)
        {
            List<SubscriptionEndpointAddModel> add = mapper.Map<List<SubscriptionEndpointAddModel>>(command.AddSubscriptionEndpoints);
            List<SubscriptionEndpointUpdateModel> update = mapper.Map<List<SubscriptionEndpointUpdateModel>>(command.UpdateSubscriptionEndpoints);
            await subscriptionService.UpdateSubscriptionEndpointsAsync(subscriptionId, add, update);
            logger.UpdateSubscriptionEndpoints(subscriptionId);
            logger.UpdatedSubscriptionEndpointsInfo(update);
            logger.AddedSubscriptionEndpointsInfo(add);
        }

        [HttpDelete("{subscriptionEndPointId}/endpoints")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task DeleteSubscriptionEndpoints([FromRoute] int subscriptionEndPointId)
        {
            await subscriptionService.DeleteSubscriptionEndPointAsync(subscriptionEndPointId);
            logger.DeleteSubscriptionEndPoint(subscriptionEndPointId);
        }


        [HttpDelete("{subscriptionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task DeleteSubscription(int subscriptionId)
        {
            await subscriptionService.DeleteSubscriptionAsync(subscriptionId);
            logger.DeleteSubscription(subscriptionId);
        }

        [HttpGet("{subscriptionId}/IpLimitation")]
        [ProducesResponseType(typeof(List<SubscriptionIpLimitationDTO>), StatusCodes.Status200OK)]

        public async Task<List<SubscriptionIpLimitationDTO>> GetIpLimitation(int subscriptionId)
        {
            List<SubscriptionIpLimitation> ipLimitations = await subscriptionService.GetSubscriptionIpLimitationListAsync(subscriptionId);

            return mapper.Map<List<SubscriptionIpLimitationDTO>>(ipLimitations);
        }

        [HttpPut("{subscriptionId}/IpLimitation")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateIpLimitations([FromRoute] int subscriptionId, [FromBody] UpdateSubscriptionIpLimitationsUpdateCommand command)
        {
            List<SubscriptionIpLimitationAddModel> added = mapper.Map<List<SubscriptionIpLimitationAddModel>>(command.AddedIpLimitations);
            List<SubscriptionIpLimitationUpdateModel> modified = mapper.Map<List<SubscriptionIpLimitationUpdateModel>>(command.ModifiedIpLimitations);
            await subscriptionService.UpdateSubscriptionIpLimitation(subscriptionId, added, modified, command.DeletedIpLimitationIds);
            logger.UpdateSubIpLimitation(subscriptionId);
            logger.UpdatedSubIpLimitationInfo(modified);
            logger.AddedSubIpLimitationInfo(added);
        }


        [HttpPut("{subscriptionId}/SubscriptionGroupRules")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateSubscriptionGroupRules([FromBody] UpdateSubscriptionGroupRulesCommand updateSubscriptionGroupRulesCommand, [FromRoute] int subscriptionId)
        {

            var subscriptionApiRuleUpdateModels = mapper.Map<List<SubscriptionApiRuleUpdateModel>>(updateSubscriptionGroupRulesCommand.UpdateSubscriptionApiRule);
            await subscriptionService.UpdateSubscriptionGroupRulesAsync(subscriptionId, subscriptionApiRuleUpdateModels, updateSubscriptionGroupRulesCommand.IsOverride);
            logger.UpdateSubscriptionGroupRule(subscriptionId);
            logger.UpdateSubscriptionGroupRuleInfo(subscriptionId, updateSubscriptionGroupRulesCommand);
        }

		private async Task<List<SubscriptionApiSelectDTO>> GetSubscriptionApisInternal(int subscriptionId)
		{
			Subscription subscription = await subscriptionService.GetSubscriptionByIdAsync(subscriptionId);

			List<SubscriptionApi> subscriptionApis = await subscriptionService.GetSubscriptionApiListAsync(subscriptionId);

			List<ModuleApi> moduleApis = await moduleService.GetModuleApiListAsync(subscription.ModuleId);

			List<SubscriptionApiSelectDTO> subscriptionApiSelectList = new List<SubscriptionApiSelectDTO>();

			for (int i = 0; i < moduleApis.Count; i++)
			{
				SubscriptionApiSelectDTO subscriptionApiSelect = new SubscriptionApiSelectDTO
				{
					ModuleApi = mapper.Map<ModuleApiDTO>(moduleApis[i])
				};

				SubscriptionApi SubscriptionApi = subscriptionApis.Find(s => s.ModuleApiId == moduleApis[i].Id);

				if (SubscriptionApi != null)
				{
					subscriptionApiSelect.SubscriptionApi = mapper.Map<SubscriptionApiDTO>(SubscriptionApi);
				}

				subscriptionApiSelectList.Add(subscriptionApiSelect);
			}

			return subscriptionApiSelectList;
		}

		private async Task<List<SubscriptionEndpointSelectDTO>> GetSubscriptionEndpointsInternal(int subscriptionId)
		{
			Subscription subscription = await subscriptionService.GetSubscriptionByIdAsync(subscriptionId);

			List<SubscriptionEndpoint> subscriptionEndpoints = await subscriptionService.GetSubscriptionEndpointListAsync(subscriptionId);

			List<ModuleEndpointGetModel> moduleEndpoints = await moduleService.GetModuleEndPointListAsync(subscription.ModuleId);

			List<SubscriptionEndpointSelectDTO> subscriptionApiSelectList = new List<SubscriptionEndpointSelectDTO>();

			for (int i = 0; i < moduleEndpoints.Count; i++)
			{
				SubscriptionEndpointSelectDTO subscriptionEndpointSelect = new SubscriptionEndpointSelectDTO
				{
					ModuleEndpoint = mapper.Map<ModuleEndpointDTO>(moduleEndpoints[i])
				};

				SubscriptionEndpoint subscriptionEndpoint = subscriptionEndpoints.Find(s => s.ModuleEndPointId == moduleEndpoints[i].Id);

				if (subscriptionEndpoint != null)
				{
					subscriptionEndpointSelect.SubscriptionEndpoint = mapper.Map<SubscriptionEndpointDTO>(subscriptionEndpoint);
				}

				subscriptionApiSelectList.Add(subscriptionEndpointSelect);
			}

			return subscriptionApiSelectList;
		}
	}
}