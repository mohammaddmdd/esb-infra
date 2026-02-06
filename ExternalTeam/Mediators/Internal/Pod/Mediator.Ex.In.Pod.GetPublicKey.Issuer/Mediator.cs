using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models.ResultModels;

namespace Mediator.Ex.In.Pod.GetPublicKey.Issuer
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var getPublicKey = dispatcherMessage.GetExtraValue<string>($"{IssuerConsts.Response}-{IssuerConsts.GetPublicKeyMediatorName}");
                var getPublicKeyResponse = getPublicKey.JsonDeserialize<GetPublicKeyResponse>();
                if (getPublicKeyResponse.IsSuccess)
                    dispatcherMessage.IsPreMediationStep = true;
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.OcpNullCustomer);
                    dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                    dispatcherMessage.ContentType = IssuerConsts.JsonContentType;
                    dispatcherMessage.FlowState = false;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
