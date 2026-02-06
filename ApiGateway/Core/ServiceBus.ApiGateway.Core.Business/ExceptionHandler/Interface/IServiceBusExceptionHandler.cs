using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface
{
    public interface IServiceBusExceptionHandler
    {
        Task HandleExceptionAndWriteResponseAsync(RequestContext context, Exception exception);
        Task HandleExceptionAndFillResponse(Exception exception, ExceptionHandlerResponse response);
    }
}
