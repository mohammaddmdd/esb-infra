using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;

namespace ServiceBus.ORMProvider.Interfaces
{
    public interface IDataBaseEngineHandler
    {
        Task<IQueueResponseModel> ComputeAsync(IDbRequestModel requestDb);
    }
}
