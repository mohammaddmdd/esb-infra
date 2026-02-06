using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.CircuitBreaker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.CircuitBreaker
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CircuitBreakerController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICircuitBreakerService _circuitBreakerService;
        private readonly ILogger<CircuitBreakerController> _logger;

        public CircuitBreakerController(ILogger<CircuitBreakerController> logger,
            ICircuitBreakerService circuitBreakerService, IMapper mapper)
        {
            _logger = logger;
            _circuitBreakerService = circuitBreakerService;
            _mapper = mapper;
        }

        [ProducesResponseType(typeof(IEnumerable<CurrentCircuitBreakerStateDto>), StatusCodes.Status200OK)]
        [HttpGet("getCurrentCircuitBreakerStates")]
        public async Task<IEnumerable<CurrentCircuitBreakerStateDto>> GetCurrentCircuitBreakerStates()
        {
             List<CurrentCircuitBreakerState> currentCircuitBreakerState = await _circuitBreakerService.GetCurrentCircuitBreakerStateListAsync();
            return _mapper.Map<IEnumerable<CurrentCircuitBreakerStateDto>>(currentCircuitBreakerState);
        }

        [ProducesResponseType(typeof(IEnumerable<CircuitbreakeStateChangeHistoryDto>), StatusCodes.Status200OK)]
        [HttpGet("getCircuitbreakeStateChangeHistorys")]
        public async Task<IEnumerable<CircuitbreakeStateChangeHistoryDto>> GetCircuitbreakeStateChangeHistorys()
        {
            List<CircuitbreakeStateChangeHistory> circuitbreakeStateChangeHistory = await _circuitBreakerService.GetCircuitbreakeStateChangeHistoryListAsync();
            return _mapper.Map<IEnumerable<CircuitbreakeStateChangeHistoryDto>>(circuitbreakeStateChangeHistory);
        }

        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [HttpGet("detailCircuitbreakeStateChangeHistory/{circuitBreakerId}")]
        public async Task<string> DetailCircuitbreakeStateChangeHistory([FromRoute] int circuitBreakerId)
        {
            return await _circuitBreakerService.GetCircuitbreakeStateChangeHistoryAsync(circuitBreakerId);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("closeCircuitManually")]
        public async Task CloseCircuitManually([FromBody] CloseCircutBreakerModelDto closeCircutBreakerModelDto)
        {
            await _circuitBreakerService.CloseCircuitManually(closeCircutBreakerModelDto.CircuitId);
        }

        [HttpGet("preview/{from}/{to}")]
        [ProducesResponseType(typeof(IEnumerable<CircuitbreakeStateChangeHistoryDto>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<CircuitbreakeStateChangeHistoryDto>> ShowPreview(DateTime from, DateTime to)
        {
            if ((to - from).TotalDays > 5)
                throw new Exception("بازه زمانی نباید بیشتر از  5 روز باشد.");

            List<CircuitbreakeStateChangeHistory> records = await _circuitBreakerService.GetHistoryItemsAsync(from, to);
            return _mapper.Map<IEnumerable<CircuitbreakeStateChangeHistoryDto>>(records);
        }
    }
}
