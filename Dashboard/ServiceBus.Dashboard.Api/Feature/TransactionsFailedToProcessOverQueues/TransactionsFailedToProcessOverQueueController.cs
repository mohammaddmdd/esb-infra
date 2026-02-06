using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.Dashboard.Api.SharedModel.Feature.TransactionsFailedToProcessOverQueues.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.TransactionsFailedToProcessOverQueues
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsFailedToProcessOverQueueController : ControllerBase
    {

        private ITransactionsFailedToProcessOverQueueService _service;
        private readonly ContradictionOption _contradictionOption;

        public TransactionsFailedToProcessOverQueueController(ITransactionsFailedToProcessOverQueueService service, ContradictionOption contradictionOption)
        {
            _service = service;
            _contradictionOption = contradictionOption;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task SendToQueue([FromBody] IEnumerable<long> Ids)
        {
            await _service.SendAsync(Ids.ToList());
        }

        [HttpGet("preview/{from}/{to}")]
        [ProducesResponseType(typeof(IEnumerable<TransactionsFailedToProcessOverQueueDto>), StatusCodes.Status200OK)]
        public async Task<List<TransactionsFailedToProcessOverQueueDto>> Get(DateTime from, DateTime to)
        {
            var transactions = await _service.Get(from, to, _contradictionOption.MaxPeriodDay);
            return TransactionsFailedToProcessOverQueueMapper.Map(transactions);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<string> GetById([FromRoute] long id)
        {
            var transactions = await _service.GetById(id);
            return transactions.BatchTransaction;
        }
    }
}
