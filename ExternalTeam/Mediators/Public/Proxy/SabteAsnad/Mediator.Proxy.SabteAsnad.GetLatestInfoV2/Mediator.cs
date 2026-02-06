using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Shared;
using Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
//ESBEX-3657
namespace Mediator.Proxy.SabteAsnad.GetLatestInfoV2
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitaad, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Nix, StringComparison.OrdinalIgnoreCase))
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.Sitaad, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SitaadResponse>() ?? throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                    if (response.IsSuccess)
                        dispatcherMessage.EndPointResponse = SuccessSitaadResult.SuccessCreate(response).ToSafeJson();
                    
                    else
                        dispatcherMessage.EndPointResponse = UnSuccessSitaadResult.UnsuccessCreate(response).ToSafeJson();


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
