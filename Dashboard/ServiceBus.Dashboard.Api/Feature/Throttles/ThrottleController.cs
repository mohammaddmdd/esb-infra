using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Throttles.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.Throttles
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ThrottleController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IThrottleService _throttleService;
        private readonly ILogger<ThrottleController> _logger;
        public ThrottleController(ILogger<ThrottleController> logger,
            IThrottleService throttleService,
            IMapper mapper)
        {
            _logger = logger;
            _throttleService = throttleService;
            _mapper = mapper;
        }

        [ProducesResponseType(typeof(IEnumerable<ThrottleDto>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IEnumerable<ThrottleDto>> GetThrottles()
        {
            List<Throttle> appSettings = await _throttleService.GetThrottleListAsync();
            return _mapper.Map<IEnumerable<ThrottleDto>>(appSettings);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{throttleId}")]
        public async Task DeleteThrottle([FromRoute] Guid throttleId)
        {
            await _throttleService.DeleteThrottleAsync(throttleId);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{throttleId}")]
        public async Task RestoreThrottle([FromRoute] Guid throttleId)
        {
            await _throttleService.RestoreThrottleAsync(throttleId);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("backupthrottle")]
        public async Task BackupThrottle()
        {
            await _throttleService.BackupThrottleAsync();
        }

        [HttpGet("{throttleId}/downloadthrottle")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileResult> DownloadThrottleFile([FromRoute] Guid throttleId)
        {
            string result = await _throttleService.DownloadThrottleFilesAsync(throttleId);
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }
    }
}
