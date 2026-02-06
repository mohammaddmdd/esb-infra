using ServiceBus.ApiGateway.Core.Business.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.RequestHandler
{
    public interface IIncrementThrottleHandler
    {
        Task HandleAsync(RequestResponseModel requestResponse);
    }
}
