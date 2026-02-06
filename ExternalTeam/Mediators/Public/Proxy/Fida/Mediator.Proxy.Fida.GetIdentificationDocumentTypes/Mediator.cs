using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Models;
using Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Shared;
using Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Models.SubModels;

//ESBEX-3494
namespace Mediator.Proxy.Fida.GetIdentificationDocumentTypes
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
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                    bool isPure = false;
                    if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.IsPure))
                        isPure = dispatcherMessage.RequestHeaders[MediatorConst.IsPure][0].ToSafeBool();

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>() ?? throw new MediatorException("ResponseIsnull", (int)RsCodeType.UnknownError);

                    if (isPure)
                    {
                        if (response.IsSuccess)
                            dispatcherMessage.EndPointResponse = response.ResultData?.Data?.ToSafeJson();
                        else
                            dispatcherMessage.EndPointResponse = string.Empty;
                    }
                    else
                    {
                        Result result;
                        if (response.IsSuccess)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                        else
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError));
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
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
