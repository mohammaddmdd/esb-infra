using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Proxy.Post.GetAddressByPostCodeV02.Models;
using Mediator.Proxy.Post.GetAddressByPostCodeV02.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3301
//ESBEX-2875
namespace Mediator.Proxy.Post.GetAddressByPostCodeV02
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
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
            if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadURI, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response is null)
                        throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);
                    else if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).ToJson();
                    }
                }
                else if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.NixURI, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response is null)
                        throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);
                    else if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                        dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }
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