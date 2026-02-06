using Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels;
using Mediator.Proxy.Fida.GetPoliticalRepresentation.Helpers;
using Mediator.Proxy.Fida.GetPoliticalRepresentation.Models;
using Mediator.Proxy.Fida.GetPoliticalRepresentation.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-3496
namespace Mediator.Proxy.Fida.GetPoliticalRepresentation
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
                throw;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase)
                   )
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                    var isPure = false;
                    var isPureConfig = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsPureConfig);

                    if (!string.IsNullOrWhiteSpace(isPureConfig))
                        isPure = isPureConfig.ToSafeBool();
                    else if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.IsPure))
                        isPure = dispatcherMessage.RequestHeaders[MediatorConst.IsPure][0].ToSafeBool();

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                    if (isPure)
                    {
                        if (response.IsSuccess)
                            dispatcherMessage.EndPointResponse = FidaResultData.Create(response.ResultData).ToSafeJson();
                        else
                            dispatcherMessage.EndPointResponse = string.Empty;
                    }
                    else
                    {
                        Result result;

                        if (response.IsSuccess)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response.ResultData);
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
