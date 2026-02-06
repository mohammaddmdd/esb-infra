using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;

namespace ServiceBus.ApiGateway.Core.Business.ExceptionHandler
{
    public class ExceptionHandlerFactory : IExceptionHandlerFactory
    {
        private readonly IServiceBusExceptionHandler _exceptionHandlerVer02;
        private readonly IRequestManager _requestManager;
        private readonly ILogger _logger;
        private readonly IBackendCacheService _cacheService;

        public ExceptionHandlerFactory(
            IExceptionHandlerVer2 exceptionHandlerVer02,
            IRequestManager requestManager,
            ILogger<ExceptionHandlerFactory> logger,
            IBackendCacheService cacheService)
        {
            _exceptionHandlerVer02 = exceptionHandlerVer02;
            _requestManager = requestManager;
            _logger = logger;
            _cacheService = cacheService;
        }

        public async Task HandleAndWriteResponse(RequestContext context, Exception exception, int acceptVersion)
        {
            var response = new ExceptionHandlerResponse
            {
                HttpStatusCode = (HttpStatusCode)context.Response.StatusCode,
                ContentType = context.Response.ContentType
            };
            await HandleAndGetResponse((RequestResponseModel)context.RequestResponse, exception, response, acceptVersion);
            context.Response.ContentType = response.ContentType;
            context.Response.StatusCode = (int)response.HttpStatusCode;
            foreach (var responseHeader in response.Headers)
            {
                if (context.Response.Headers.ContainsKey(responseHeader.Key))
                    context.Response.Headers[responseHeader.Key] = responseHeader.Value;
                else context.Response.Headers.Add(responseHeader.Key, responseHeader.Value);
            }
            context.Response.Body = Encoding.UTF8.GetBytes(response.Body);
        }

        public async Task HandleAndGetResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, int acceptVersion)
        {
            var mediatorName = $"Mediator.ExceptionHandler.V{acceptVersion}";
            var mediator = await MediatorManagerService.GetMediator<IExceptionMediator>(mediatorName, logState: requestResponse?.Module?.RequestModuleApi?.LogState);
            if (mediator != null)
                await mediator.MediateResponse(requestResponse, exception, response, _requestManager, _logger, _cacheService);
            else
            {
                _logger.LogError($"Mediator not found. Name: {mediatorName}");
                await _exceptionHandlerVer02.HandleExceptionAndFillResponse(exception, response);
            }
        }
    }
}
