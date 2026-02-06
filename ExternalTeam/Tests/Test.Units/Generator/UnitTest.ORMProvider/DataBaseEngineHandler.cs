using System.Threading.Tasks;
using UnitTest.Interfaces;

namespace UnitTest.ORMProvider
{
    public class DataBaseEngineHandler : IDataBaseEngineHandler
    {
        private readonly IDbHandler _sqlDbHandler;
        public DataBaseEngineHandler(IDbRequestHandlerServiceResolver serviceResolver)
        {
            _sqlDbHandler = serviceResolver.GetServiceByName("sql");
        }

        public async Task<object> ComputeAsync(IDbRequestModel requestDb)
        {
            object response = null;

            switch (requestDb.DbKind)
            {
                case "sql":
                    {
                        response = await _sqlDbHandler.ProcessAsync(requestDb);
                        break;
                    }
            }
            return response;
        }
    }
}
