using Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Shared;
using Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-3304
namespace Mediator.Proxy.BonyadeShahid.GetIsargarInfo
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
            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsnull", (int)RsCodeType.UnknownError);
                    Result result;
                    if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError));
                    else
                        result = Result.Create(response);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
