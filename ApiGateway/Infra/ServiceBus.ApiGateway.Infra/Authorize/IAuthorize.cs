using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Infra.Authorize
{
    public interface IAuthorize
    {
        Task<SubscriptionModel> GetClientAccessAsync(RequestResponseModel requestResponseModel);
    }
}
