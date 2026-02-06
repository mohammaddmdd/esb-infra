using System.Data;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;

namespace ServiceBus.ORMProvider.Dapper.Interfaces
{
    public interface IDapperHandler
    {
        Task<IQueueResponseModel> RunAsync(IDbConnection connection, IDbRequestModel requestDb);
    }
}
