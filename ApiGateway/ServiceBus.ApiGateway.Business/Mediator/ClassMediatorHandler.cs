using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.Mediator
{
    public class ClassMediatorHandler : IMediatorHandler
    {
        private readonly ILogger _logger;
        private readonly IBackendCacheService _cacheService;

        public ClassMediatorHandler(ILogger<ClassMediatorHandler> logger, IBackendCacheService cacheService)
        {
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task CallGlobalFunctionMediator(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var mediatorName = "MEDIATOR.INFRA.GLOBALFUNCTIONS";

            try
            {
                var mediator = await MediatorManagerService.GetMediator<ISingleFlowMediator>(mediatorName, logState: dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
                if (mediator == null)
                {
                    _logger.MediatorNotFound($"{mediatorName}:InFlow");
                    throw new MediatorException($"{mediatorName} Not Found", 800);
                }
                _logger.MediatorProcessStart($"{mediatorName}:InFlow. Input: {dispatcherMessage.GlobalFunctionInputParams.ToJson()}", 
                    dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

                await mediator.MediateInFlow(dispatcherMessage, _logger, requestManager, _cacheService);

                _logger.LogWithState($"{mediatorName} Result: {dispatcherMessage.GlobalFunctionResponse.ToJson()}" ,
                    dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
            }
            catch (MediatorException ex)
            {
                _logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception exception)
            {
                _logger.MediatorException(mediatorName, exception);
                throw;
            }
        }


        public async Task CallInFlowMediator(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var mediatorName = dispatcherMessage.GetMediatorName();
            var mediatorUsingVersion = dispatcherMessage.GetMediatorUsingVersion();
            try
            {
                var mediator = await MediatorManagerService.GetMediator<ISingleFlowMediator>(mediatorName, mediatorUsingVersion, logState: dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
                if (mediator == null)
                {
                    _logger.MediatorNotFound($"{mediatorName}:{mediatorUsingVersion}:InFlow");
                    throw new MediatorException($"{mediatorName}:{mediatorUsingVersion} Not Found", 800);
                }
                _logger.MediatorProcessStart($"{mediatorName}:{mediatorUsingVersion}:InFlow", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);

                await mediator.MediateInFlow(dispatcherMessage, _logger, requestManager, _cacheService);

                if (!dispatcherMessage.IsPreMediationStep)
                {
                    if (dispatcherMessage.QueueRequest == null)
                    {
                        if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                            _logger.HttpRequestBody(dispatcherMessage);
                        else if (dispatcherMessage.MediatorIndex != dispatcherMessage.MediatorNamespaces?.Count - 1)
                            _logger.EndPointResponse(dispatcherMessage);
                    }
                    else
                        _logger.QueueRequestBody(dispatcherMessage);
                }

                //if (dispatcherMessage.IrreversibleMediator?.ToLowerInvariant() == mediatorName.ToLowerInvariant())
                //    dispatcherMessage.Irreversible = true;
                _logger.MediatorProcessEnd($"{mediatorName}:{mediatorUsingVersion}:InFlow", 
                    dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
            }
            catch (MediatorException ex)
            {
                _logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception exception)
            {
                _logger.MediatorException($"{mediatorName}:{mediatorUsingVersion}", exception);
                throw;
            }
        }

        public async Task CallOutFlowMediator(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var mediatorName = dispatcherMessage.GetMediatorName();
            var mediatorUsingVersion = dispatcherMessage.GetMediatorUsingVersion();
            try
            {
                var mediator = await MediatorManagerService.GetMediator<IBaseMediator>(mediatorName, mediatorUsingVersion, logState: dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
                switch (mediator)
                {
                    case null:
                        _logger.MediatorNotFound($"{mediatorName}:{mediatorUsingVersion}:OutFlow");
                        throw new MediatorException($"{mediatorName}:{mediatorUsingVersion} Not Found.", 800);
                    case IMediator med:
                        await MediateOutFlow(dispatcherMessage, $"{mediatorName}:{mediatorUsingVersion}", med, requestManager);
                        break;
                    case ISingleFlowMediator _ when dispatcherMessage.GetMediatorName() == "MEDIATOR.EMPTY":
                        _logger.HttpResponseBody(dispatcherMessage);
                        _logger.LogWithState("Mediator is SingleFlow." , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
                        return;
                    case ISingleFlowMediator _ when dispatcherMessage.GetMediatorName() != "MEDIATOR.EMPTY":
                        _logger.LogWithState("Mediator is SingleFlow.", dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
                        return;
                }
            }
            catch (MediatorException ex)
            {
                _logger.LogWarning(ex, ex.Message);
                dispatcherMessage.SetReverseActivation();
                throw;
            }
            catch (Exception exception)
            {
                _logger.MediatorException($"{mediatorName}:{mediatorUsingVersion}", exception);
                dispatcherMessage.SetReverseActivation();
                throw;
            }

        }

        private async Task MediateOutFlow(DispatcherMessage dispatcherMessage, string mediatorName, IMediator med, IRequestManager requestManager)
        {
            _logger.MediatorProcessStart($"{mediatorName}:OutFlow" , dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
            _logger.HttpResponseBody(dispatcherMessage);

            if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps != null && dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.Any())
                if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].PersistEndpointReq)
                    await requestManager.SendingEndpointLogToQueue(dispatcherMessage);

            await med.MediateOutFlow(dispatcherMessage, _logger, requestManager, _cacheService);

            if (dispatcherMessage.MediatorIndex < dispatcherMessage.MediatorNamespaces?.Count - 1)
                _logger.EndPointResponse(dispatcherMessage);
            _logger.MediatorProcessEnd($"{mediatorName}:OutFlow", 
                dispatcherMessage.RequestResponse?.Module?.RequestModuleApi?.LogState);
        }
    }
}
