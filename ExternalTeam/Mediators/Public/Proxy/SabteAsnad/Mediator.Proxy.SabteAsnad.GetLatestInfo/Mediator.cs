using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Proxy.SabteAsnad.GetLatestInfo.Shared;
using Mediator.Proxy.SabteAsnad.GetLatestInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3307
namespace Mediator.Proxy.SabteAsnad.GetLatestInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadURI, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase)
                   )
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    inputRequest.Validate(dispatcherMessage);
                }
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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.UnknownError);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadURI, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.UnknownError);
                    
                    if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        response.RsCode = (int)RsCodeType.UnknownError;
                        var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                        response.Message = message.FaMessage;
                    }

                    dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }
                if(dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase))
                {
                    IResult result;
                    Message message;

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NixResponse>() ?? throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.UnknownError);

                    if (IsSuccessResult(response.RsCode))
                        result = SabteAsnadResult.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                    else if(response.RsCode == (int)RsCodeType.RecordNotFoundGeneral)
                        result = SabteAsnadResult.CreateUnSuccess(await requestManager.GetResultMessageByRsCode(response.RsCode));                    
                    else if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        response.RsCode = (int)RsCodeType.UnknownError;
                        message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                        message.FaMessage = response.Message;
                        result = SabteAsnadResult.CreateUnSuccess(message);
                    }
                    else
                        result = SabteAsnadResult.CreateUnSuccess(await requestManager.GetResultMessageByRsCode(response.RsCode));
                                        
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

        #region PrivateMethod

        private static bool IsSuccessResult(int rscode)
        {
            return rscode == (int)RsCodeType.SuccessResult || rscode == (int)RsCodeType.RequestInProcess || rscode == (int)RsCodeType.SwitchingProtocols ||
                   rscode == (int)RsCodeType.RequestHasBeenAcceptedForProcessing;
        }

        #endregion
    }
}