using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Proxy.Fida.GetNaturalPerson.Shared;
using Mediator.Proxy.Fida.GetNaturalPerson.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using Mediator.Proxy.Fida.GetNaturalPerson.Models.SubModels;

//ESBEX-3493
namespace Mediator.Proxy.Fida.GetNaturalPerson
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
                    bool isPure = false;
                    if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                        isPure = dispatcherMessage.RequestHeaders["IsPure"][0].ToSafeBool();

                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                    if (isPure)
                    {
                        if (response.IsSuccess)
                            dispatcherMessage.EndPointResponse = response.ResultData.ToSafeJson();
                        else
                            dispatcherMessage.EndPointResponse = new NixResultData().ToSafeJson();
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
