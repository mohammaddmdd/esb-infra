using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Handler.ExceptionHandler
{
    public class ExceptionHandlerVer03 : IExceptionHandlerVer3
    {
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;

        public ExceptionHandlerVer03(IRequestManager requestManager, ILogger<ExceptionHandlerVer03> logger)
        {
            _requestManager = requestManager;
            _logger = logger;
        }

        public async Task HandleExceptionAndWriteResponseAsync(HttpContext context, Exception exception)
        {
            var response = new ExceptionHandlerResponse
            {
                HttpStatusCode = (HttpStatusCode)context.Response.StatusCode,
                ContentType = context.Response.ContentType
            };

            await HandleExceptionAndFillResponse(exception, response);
            context.Response.ContentType = response.ContentType;

            await context.Response.WriteAsync(response.Body);
        }
        public async Task HandleExceptionAndFillResponse(Exception exception, ExceptionHandlerResponse response)
        {

            response.Headers[Core.Business.Constants.Header.ResponseSchema] = Core.Business.Constants.ResponseSchema.ESB;

            _logger.LogError(exception, exception.Message);

            response.ContentType = "application/json";
            var message = new
            {
                status = 401,
                description = "Invalid credential",
                result = new object[]
                {
                   new
                   {
                       code = "INVALID_CREDENTIAL",
                       param = "",
                       values = new string[] { },
                       description = "Invalid credential"
                   }
                }
            }.ToJson();

            response.Body = message;

        }

    }
}
