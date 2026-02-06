using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Mediator
{
    public interface IBaseMediator
    {

    }

    public interface IExceptionMediator : IBaseMediator
    {
        Task MediateResponse(RequestResponseModel requestResponse,Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger);
        Task MediateResponse(RequestResponseModel requestResponse,Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService)
           => MediateResponse(requestResponse, exception, response, requestManager, logger);

    }

    public interface IAuthenticationMediator : IBaseMediator
    {
        Task<AuthenticateResult> AuthenticateAsync(RequestContext requestContext, IRequestManager requestManager, ILogger logger);
    }

    public interface IEventWrapperSingleFlowMediator : IBaseMediator
    {
        Task MediateInflow(KafkaMessageModel messageModel,RequestResponseModel requestResponse, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService);

    }

    public interface IEventWrapperMediator : IEventWrapperSingleFlowMediator
    {
        new Task MediateInflow(KafkaMessageModel messageModel, RequestResponseModel requestResponse, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService);
        Task MediateOutflow(KafkaMessageModel messageModel, RequestResponseModel requestResponse, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService);
    }

    public interface IMediator : ISingleFlowMediator
    {
        new Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService);

        Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService);
    }

    public interface ISingleFlowMediator : IBaseMediator
    {
        Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService);
    }

}
