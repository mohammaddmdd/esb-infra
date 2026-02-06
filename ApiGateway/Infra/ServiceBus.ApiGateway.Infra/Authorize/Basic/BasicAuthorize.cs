using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace ServiceBus.ApiGateway.Infra.Authorize.Basic
{
    public sealed class  BasicAuthorize: AuthorizationPolicy, IBasicAuthorize
    {
        public BasicAuthorize(ILogger<BasicAuthorize> logger, IRequestManager requestManager) : base(logger, requestManager)
        {
        }

        public async Task<SubscriptionModel> EvaluationAsync(RequestResponseModel requestResponseModel)
        {
            return await GetClientAccessAsync(requestResponseModel);
        }
    }
}
