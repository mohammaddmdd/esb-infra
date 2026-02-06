using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ORMProvider.Interfaces;

namespace ServiceBus.ORMProvider
{
    public class DataBaseEngineHandler : IDataBaseEngineHandler
    {
        private readonly ILogger<DataBaseEngineHandler> _logger;
        private readonly IDbHandler _sqlDbHandler;
        private readonly IDbHandler _mySqlDbHandler;
        private readonly IDbHandler _oracleDbHandler;

        public DataBaseEngineHandler(ILogger<DataBaseEngineHandler> logger, IDbRequestHandlerServiceResolver serviceResolver)
        {
            _logger = logger;
            _sqlDbHandler = serviceResolver.GetServiceByName("sql");
            _mySqlDbHandler = serviceResolver.GetServiceByName("mysql");
            _oracleDbHandler = serviceResolver.GetServiceByName("oracle");
        }

        public async Task<IQueueResponseModel> ComputeAsync(IDbRequestModel requestDb)
        {
            _logger.LogTrace($"Start ComputeAsync dbType: {requestDb.DbKind}");
            IQueueResponseModel response = null;

            switch (requestDb.DbKind)
            {
                case "sql":
                    {
                        response = await _sqlDbHandler.ProcessAsync(requestDb);
                        break;
                    }
                case "mysql":
                    {
                        response = await _mySqlDbHandler.ProcessAsync(requestDb);
                        break;
                    }
                case "oracle":
                    {
                        response = await _oracleDbHandler.ProcessAsync(requestDb);
                        break;
                    }
            }

            _logger.LogTrace($"End ComputeAsync");

            return response;
        }
    }
}
