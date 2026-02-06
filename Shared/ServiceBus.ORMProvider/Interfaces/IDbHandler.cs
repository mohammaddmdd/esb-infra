using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;

namespace ServiceBus.ORMProvider.Interfaces
{
    public interface IDbHandler
    {
        Task<IQueueResponseModel> ProcessAsync(IDbRequestModel requestDb);
    }
}
