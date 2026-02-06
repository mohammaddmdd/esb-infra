using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Business.RequestHandler
{
    public interface IRequestHandlerSync
    {
        //Task HandleSync(RedirectContext redirectContext);
        Task HandleSync(RequestContext requestContext);
        Task<ResponseMessage> HandleSync(RequestResponseModel requestResponse, RuleEngineModel ruleEngineModel,RequestContext requestContext);
    }

    public interface IRequestHandlerAsync
    {
        Task<ResponseMessage> HandleAsync(RequestContext requestContext);
    }

    public interface IRequestHandlerAsyncInquiry
    {
        Task<ResponseMessage> HandleAsyncInquiry(RequestContext requestContext);
    }
}
