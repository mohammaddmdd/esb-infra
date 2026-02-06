using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Threading.Tasks;


namespace ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface
{
    public interface IExceptionHandlerFactory
    {
        Task HandleAndWriteResponse(RequestContext context, Exception exception, int acceptVersion);
        Task HandleAndGetResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, int acceptVersion);
    }
}
