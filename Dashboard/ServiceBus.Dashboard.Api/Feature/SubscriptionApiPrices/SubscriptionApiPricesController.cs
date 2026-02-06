using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApiPrices.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApiPrices.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.SubscriptionApiPrices
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionApiPricesController
    {
        private readonly IMapper _mapper;
        private readonly ISubscriptionApiPriceService _subscriptionApiPriceService;
        private readonly ILogger<SubscriptionApiPricesController> _logger;
        public SubscriptionApiPricesController(IMapper mapper, ILogger<SubscriptionApiPricesController> logger, ISubscriptionApiPriceService subscriptionApiPriceService)
        {
            _subscriptionApiPriceService = subscriptionApiPriceService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SubscriptionApiPriceDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<SubscriptionApiPriceDTO>> GetSubscriptionApiPrices([FromQuery] int? subscriptionApiId)
        {
            List<SubscriptionApiPrice> subscriptionApiPrices =
                await _subscriptionApiPriceService.GetSubscriptionApiPricesAsync(subscriptionApiId);

            return _mapper.Map<IEnumerable<SubscriptionApiPriceDTO>>(subscriptionApiPrices);
        }

        [HttpGet("{subscriptionApiPriceId}")]
        [ProducesResponseType(typeof(SubscriptionApiPriceDTO), StatusCodes.Status200OK)]
        public async Task<SubscriptionApiPriceDTO> GetSubscriptionApiPrice([FromRoute] int subscriptionApiPriceId)
        {
            SubscriptionApiPrice subscriptionApiPrice =
                await _subscriptionApiPriceService.GetSubscriptionApiPriceByIdAsync(subscriptionApiPriceId);

            return _mapper.Map<SubscriptionApiPriceDTO>(subscriptionApiPrice);
        }

        [HttpPut("{subscriptionApiPriceId}")]
        [ProducesResponseType(typeof(SubscriptionApiPriceDTO), StatusCodes.Status200OK)]
        public async Task<SubscriptionApiPriceDTO> UpdateSubscriptionApiPrice([FromRoute] int subscriptionApiPriceId, [FromBody] UpdateSubscriptionApiPriceCommand command)
        {
            SubscriptionApiPriceUpdateModel subscriptionApiPriceUpdateModel = _mapper.Map<SubscriptionApiPriceUpdateModel>(command);
            SubscriptionApiPrice subscriptionApiPrice =
                await _subscriptionApiPriceService.UpdateSubscriptionApiPrice(subscriptionApiPriceId, subscriptionApiPriceUpdateModel);
            _logger.UpdateSubscriptionApiPrice(subscriptionApiPriceId);
            _logger.UpdatedSubscriptionApiPriceInfo(subscriptionApiPrice);
            return _mapper.Map<SubscriptionApiPriceDTO>(subscriptionApiPrice);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{subscriptionApiPriceId}")]
        public async Task DeleteSubscriptionApiPrice([FromRoute] int subscriptionApiPriceId)
        {
            await _subscriptionApiPriceService.DeleteSubscriptionApiPriceAsync(subscriptionApiPriceId);
            _logger.DeleteSubscriptionApiPrice(subscriptionApiPriceId);
        }

        [HttpPost]
        [ProducesResponseType(typeof(SubscriptionApiPriceDTO), StatusCodes.Status200OK)]
        public async Task<SubscriptionApiPriceDTO> CreateSubscriptionApiPrice([FromBody] CreateSubscriptionApiPriceCommand command)
        {
            SubscriptionApiPriceAddModel subscriptionApiPriceAddModel = _mapper.Map<SubscriptionApiPriceAddModel>(command);
            subscriptionApiPriceAddModel.FromDate = subscriptionApiPriceAddModel.FromDate.Date;
            SubscriptionApiPrice subscriptionApiPrice = await _subscriptionApiPriceService.CreateSubscriptionApiPriceAsync(subscriptionApiPriceAddModel);
            _logger.AddSubscriptionApiPrice(subscriptionApiPrice.Id);
            _logger.AddedSubscriptionApiPriceInfo(subscriptionApiPrice);
            return _mapper.Map<SubscriptionApiPriceDTO>(subscriptionApiPrice);
        }
    }
}
