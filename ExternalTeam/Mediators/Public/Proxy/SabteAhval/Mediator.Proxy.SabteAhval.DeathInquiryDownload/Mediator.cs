using Mediator.Proxy.SabteAhval.DeathInquiryDownload.Models;
using Mediator.Proxy.SabteAhval.DeathInquiryDownload.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Threading.Tasks;
using System;

//ESBEX-2897, ESBEX-3380 , ESBEX-3462
namespace Mediator.Proxy.SabteAhval.DeathInquiryDownload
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                var uri = dispatcherMessage.EndPointModel.EndPointUri;

                if (uri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase) ||
                   uri.Contains(MediatorConst.SitaadURI, StringComparison.OrdinalIgnoreCase) ||
                   uri.Contains(MediatorConst.Pgsb, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response is null)
                        throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    if (response.IsSuccess)
                        dispatcherMessage.EndPointResponse = SuccessResult.Set(response).ToJson();
                    else if (response.RsCode == (int)RsCodeType.WrongInputParameters)
                        dispatcherMessage.EndPointResponse = ResultBase.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters)).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = FailedResult.Set(response).ToJson();

                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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