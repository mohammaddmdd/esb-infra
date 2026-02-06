using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Proxy.Stamp.OfflineRevokeInquiry.Shared;
using Mediator.Proxy.Stamp.OfflineRevokeInquiry.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-3549
namespace Mediator.Proxy.Stamp.OfflineRevokeInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitaad, StringComparison.OrdinalIgnoreCase))
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                }
                else
                    throw new MediatorException($"ProxyEndPointUriInvalid:EndpointUri {dispatcherMessage.EndPointModel.EndPointUri}", (int)RsCodeType.UnknownError);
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
                    throw new MediatorException("ProxyResponseIsEmpty", (int)RsCodeType.UnknownError);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitaad, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SitaadResponse>() ??
                    throw new MediatorException("ProxyResponseIsNull", (int)RsCodeType.UnknownError);

                    var result = Result.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                    throw new MediatorException($"ProxyEndPointUriInvalid:EndpointUri {dispatcherMessage.EndPointModel.EndPointUri}", (int)RsCodeType.UnknownError);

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
