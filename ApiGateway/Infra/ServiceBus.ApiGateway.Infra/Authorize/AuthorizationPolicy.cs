using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace ServiceBus.ApiGateway.Infra.Authorize
{
    public abstract class AuthorizationPolicy:IAuthorize
    {
        protected readonly ILogger Logger;
        protected readonly IRequestManager RequestManager;
        protected object ObjectMonitor = new object();

        protected AuthorizationPolicy(ILogger logger, IRequestManager requestManager)
        {
            Logger = logger;
            RequestManager = requestManager;
        }

        public virtual Task<SubscriptionModel> GetClientAccessAsync(RequestResponseModel requestResponseModel)
        {
            return RequestManager.GetClientServiceAccess(requestResponseModel);
        }

    }
}
