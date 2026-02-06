using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query.FilterModels;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query
{
    public interface IAsyncRequestQueryServices
    {
        Task<(ApiResult<object>,string)> GetAsync(AsyncRequestFilter filter);
    }
}
