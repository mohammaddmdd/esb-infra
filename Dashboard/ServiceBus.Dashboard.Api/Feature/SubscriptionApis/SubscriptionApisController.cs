using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Model;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.SubscriptionApis
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionApisController: ControllerBase
    {
        private readonly IMapper mapper;
        private readonly ISubscriptionApiService subscriptionApiService;
        private readonly ILogger<SubscriptionApisController> logger;

        public SubscriptionApisController(ISubscriptionApiService subscriptionApiService, IMapper mapper, ILogger<SubscriptionApisController> logger)
        {
            this.subscriptionApiService = subscriptionApiService;
            this.mapper = mapper;
            this.logger = logger;
        }

        [HttpGet("{subscriptionApiId}/masterInfo")]
        [ProducesResponseType(typeof(SubscriptionApiMasterInfoDTO), StatusCodes.Status200OK)]
        public async Task<SubscriptionApiMasterInfoDTO> GetSubscriptionApiMasterInfo([FromRoute]int subscriptionApiId)
        {
            var subscriptionApiMasterInfoModel = await subscriptionApiService.GetSubscriptionApiMasterInfoAsync(subscriptionApiId);

            return mapper.Map<SubscriptionApiMasterInfoDTO>(subscriptionApiMasterInfoModel);
        }

        [HttpGet("{subscriptionApiId}")]
        [ProducesResponseType(typeof(SubscriptionApiDTO), StatusCodes.Status200OK)]
        public async Task<SubscriptionApiDTO> GetSubscriptionApi([FromRoute]int subscriptionApiId)
        {
            var subscriptionApi = await subscriptionApiService.GetSubscriptionApiAsync(subscriptionApiId);

            return mapper.Map<SubscriptionApiDTO>(subscriptionApi);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SubscriptionApiModuleInfoDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<SubscriptionApiModuleInfoDTO>> GetSubscriptionApis([FromQuery]int? subscriptionId)
        {
            var subscriptionApis = await subscriptionApiService.GetSubscriptionApisAsync(subscriptionId);
            return mapper.Map<IEnumerable<SubscriptionApiModuleInfoDTO>>(subscriptionApis);
        }

        [HttpGet("{subscriptionApiId}/SubscriptionApiRules")]
        [ProducesResponseType(typeof(IEnumerable<SubscriptionApiRuleDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<SubscriptionApiRuleDTO>> GetSubscriptionApiRules([FromRoute]int subscriptionApiId)
        {
            var subscriptionApiRules = await subscriptionApiService.GetSubscriptionApiRulesAsync(subscriptionApiId);

            return mapper.Map<IEnumerable<SubscriptionApiRuleDTO>>(subscriptionApiRules);
        }

        [HttpPut("{subscriptionApiId}/SubscriptionApiRules")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task UpdateSubscriptionApiRules([FromBody] List<UpdateSubscriptionApiRuleCommand> updateSubscriptionApiRules, [FromRoute] int subscriptionApiId)
        {
            var subscriptionApiRuleUpdateModels = mapper.Map<List<SubscriptionApiRuleUpdateModel>>(updateSubscriptionApiRules);
            await subscriptionApiService.UpdateSubscriptionApiRulesAsync(subscriptionApiId, subscriptionApiRuleUpdateModels);
            logger.UpdateSubscriptionApiRule(subscriptionApiId);
            logger.UpdatedSubscriptionApiRuleInfo(subscriptionApiRuleUpdateModels);
        }

        [HttpPost("{clientId}/SubscriptionApiRulesByDefault")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task SubscriptionApiRulesByDefault([FromBody] List<string> clientInfoServiceIdList, [FromRoute] int clientId)
        {
            await subscriptionApiService.SubscriptionApiRulesByDefault(
                        clientId,
                        clientInfoServiceIdList);

        }

        [HttpGet("{subscriptionApiId}/moduleApiId")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<int> GetModuleApiId([FromRoute] int subscriptionApiId)
        {
            var dbModel = await subscriptionApiService.GetSubscriptionApiById(subscriptionApiId);

            return dbModel.ModuleApiId;
        }

    }
}
