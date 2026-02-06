using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class HelperMethods
    {
        public static RequestResponseModel GetRequestResponse(RequestContext context)
        {
            return (RequestResponseModel)context.RequestResponse;
        }
    }
}
