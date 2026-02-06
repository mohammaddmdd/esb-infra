using Microsoft.Extensions.Logging;
using Mediator.Proxy.Gomrok.WS94.Models;
using Mediator.Proxy.Gomrok.WS94.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Proxy.Gomrok.WS94.Models.SubModels;

//ESBEX-3541
namespace Mediator.Proxy.Gomrok.WS94;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            if (!dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase) && !dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitaad, StringComparison.OrdinalIgnoreCase))
                throw new MediatorException($"ProxyGomrokEndPointUriInvalid:EndpointUri {dispatcherMessage.EndPointModel.EndPointUri}", (int)RsCodeType.UnknownError);
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                throw new MediatorException("ProxyResponseIsEmpty", (int)RsCodeType.UnknownError);

            Result result;
            if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase))
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>();
                result = Result.Create(response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            else if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitaad, StringComparison.OrdinalIgnoreCase))
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SitadResponse>();
                result = Result.Create(response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            else
                throw new MediatorException($"ProxyGomrokEndPointUriInvalid:EndpointUri {dispatcherMessage.EndPointModel.EndPointUri}", (int)RsCodeType.UnknownError);
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
        }
    }
}
