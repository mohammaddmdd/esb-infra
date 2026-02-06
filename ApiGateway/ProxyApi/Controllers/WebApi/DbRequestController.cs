using System;
using System.Collections.Concurrent;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProxyApi.Models;
using ServiceBus.ORMProvider.Interfaces;

namespace ProxyApi.Controllers.WebApi
{
    [Route("Proxy/[controller]")]
    [ApiController]
    public class DbRequestController : BaseWebApiController
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public DbRequestController(IDbConnectionFactory connectionFactory, ILogger<DbRequestController> logger) : base(logger)
        {
            _connectionFactory = connectionFactory;
        }

        [Route("GetConnections")]
        [HttpPost]
        public async Task<ApiResult<ConcurrentDictionary<string, Lazy<IDbConnection>>>> GetConnections()
        {
            ApiResult<ConcurrentDictionary<string, Lazy<IDbConnection>>> result = null;
            try
            {
                if (_connectionFactory.Connections != null && _connectionFactory.Connections.Any())
                    result = await ApiResultSuccess<ConcurrentDictionary<string, Lazy<IDbConnection>>>.Create(_connectionFactory.Connections);
                else
                    result = await ApiResultSuccess<ConcurrentDictionary<string, Lazy<IDbConnection>>>.Create(null, "رکوردی یافت نشد", 1122);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                result = await ApiResultFailed<ConcurrentDictionary<string, Lazy<IDbConnection>>>.Create();
            }
            logger.LogDebug($"Res: {result?.ResultData}.");

            return result;
        }


        [Route("RemoveConnections")]
        [HttpPost]
        public async Task<ApiResult<Lazy<IDbConnection>>> RemoveConnections(BaseQueueRemoveModel model)
        {
            ApiResult<Lazy<IDbConnection>> result = null;
            try
            {
                if (_connectionFactory.Connections.TryRemove(model.ConnectionName, out var item))
                {
                    try
                    {
                        item.Value.Close();
                        item.Value.Dispose();
                    }
                    catch
                    {
                    }
                    result = await ApiResultSuccess<Lazy<IDbConnection>>.Create(item);
                }
                else
                    result = await ApiResultSuccess<Lazy<IDbConnection>>.Create(null, "رکوردی یافت نشد", 1122);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                result = await ApiResultFailed<Lazy<IDbConnection>>.Create();
            }
            logger.LogDebug($"Res: {result?.ResultData}.");

            return result;
        }

    }
}
