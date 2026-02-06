using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProxyApi.Models;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;

namespace ProxyApi.Controllers.WebApi
{
    [Route("Proxy/[controller]")]
    [ApiController]
    public class ExternalQueueController : BaseWebApiController
    {
        private readonly IActiveMqExternalCommon _externalActiveMq;
        public ExternalQueueController(IActiveMqExternalCommon externalActiveMq, ILogger<ExternalQueueController> logger) : base(logger)
        {
            _externalActiveMq = externalActiveMq;
        }

        [Route("GetConnections")]
        [HttpPost]
        public async Task<ApiResult<ConcurrentDictionary<string, Lazy<ExternalNmsConnection>>>> GetConnections()
        {
            try
            {
                if (_externalActiveMq.Connections == null || !_externalActiveMq.Connections.Any())
                    return await ApiResultSuccess<ConcurrentDictionary<string, Lazy<ExternalNmsConnection>>>.Create(null, "رکوردی یافت نشد", 1122);

                return await ApiResultSuccess<ConcurrentDictionary<string, Lazy<ExternalNmsConnection>>>.Create(_externalActiveMq.Connections);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return await ApiResultFailed<ConcurrentDictionary<string, Lazy<ExternalNmsConnection>>>.Create();
            }
        }


        [Route("RemoveConnections")]
        [HttpPost]
        public async Task<ApiResult<Lazy<ExternalNmsConnection>>> RemoveConnections(BaseQueueRemoveModel model)
        {
            try
            {
                if (_externalActiveMq.Connections == null || !_externalActiveMq.Connections.Any() ||
                    !_externalActiveMq.Connections.TryRemove(model.ConnectionName, out var connectionToRemove))
                        return await ApiResultSuccess<Lazy<ExternalNmsConnection>>.Create(null, "رکوردی یافت نشد", 1122); ;

                if(connectionToRemove.Value.Dispose())
                    return await ApiResultSuccess<Lazy<ExternalNmsConnection>>.Create(connectionToRemove);
                
               return await ApiResultFailed<Lazy<ExternalNmsConnection>>.Create();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"failed to remove and dispose external queue with name : {model.ConnectionName} - {ex.Message}");
                return await ApiResultFailed<Lazy<ExternalNmsConnection>>.Create();
            }
            
        }

    }
}