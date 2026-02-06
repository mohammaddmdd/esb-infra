using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Infra.Handlers.Interface
{
    public interface IAuthorizeHandler
    {
        Task<SubscriptionModel> EvaluationAsync(RequestResponseModel requestResponse, List<string> oAuthScopes = null);

        Task<bool> EvaluationByAuthSchemaAsync(RequestResponseModel requestResponse);
    }
}
