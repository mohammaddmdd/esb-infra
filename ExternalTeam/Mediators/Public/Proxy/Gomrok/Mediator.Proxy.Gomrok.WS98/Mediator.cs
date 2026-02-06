using Mediator.Proxy.Gomrok.WS98.Models;
using Mediator.Proxy.Gomrok.WS98.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3539
namespace Mediator.Proxy.Gomrok.WS98
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase) &&
                    !dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitad, StringComparison.OrdinalIgnoreCase))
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ProxyGomrokResponseIsEmpty", (int)RsCodeType.UnknownError);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>() ??
                    throw new MediatorException("ProxyGomrokResponseIsNull", (int)RsCodeType.UnknownError);

                    var result = Result.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitad, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SitadResponse>() ??
                    throw new MediatorException("ProxyGomrokResponseIsNull", (int)RsCodeType.UnknownError);

                    var result = Result.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                    throw new MediatorException($"ProxyGomrokEndPointUriInvalid:EndpointUri {dispatcherMessage.EndPointModel.EndPointUri}", (int)RsCodeType.UnknownError);

                dispatcherMessage.ContentType = MediatorConst.ContentTypeValue;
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
}
