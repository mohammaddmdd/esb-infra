using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Interfaces;

namespace Simulator.ORMProvider
{
    public class DataBaseEngineHandler : IDataBaseEngineHandler
    {
        private readonly ILogger<DataBaseEngineHandler> _logger;
        private readonly IDbHandler _sqlDbHandler;
        public DataBaseEngineHandler(ILogger<DataBaseEngineHandler> logger, IDbRequestHandlerServiceResolver serviceResolver)
        {
            _logger = logger;
            _sqlDbHandler = serviceResolver.GetServiceByName("sql");
        }

        public async Task<object> ComputeAsync(IDbRequestModel requestDb)
        {
            _logger.LogInformation($"Start ComputeAsync dbType: {requestDb.DbKind}");
            object response = null;

            switch (requestDb.DbKind)
            {
                case "sql":
                    {
                        response = await _sqlDbHandler.ProcessAsync(requestDb);
                        break;
                    }
            }

            _logger.LogInformation($"End ComputeAsync");

            return response;
        }
    }
}
