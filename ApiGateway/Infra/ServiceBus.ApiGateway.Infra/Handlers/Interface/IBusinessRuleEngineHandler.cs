using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Handlers.Interface
{
    public interface IBusinessRuleEngineHandler
    {
        Task<(bool IsSuccess, ResponseMessage FailedResponse)> InputProcessAsync(RequestResponseModel requestResponse, RequestContext requestContext);
        Task<(bool IsSuccess, ResponseMessage Response)> OutputProcessAsync(RequestResponseModel requestResponse, RequestContext requestContext);
        Task<(bool IsSuccess, ResponseMessage Response)> OutPutFilterProcessAsync(RequestResponseModel requestResponse, RequestContext requestContext);
    }
}
