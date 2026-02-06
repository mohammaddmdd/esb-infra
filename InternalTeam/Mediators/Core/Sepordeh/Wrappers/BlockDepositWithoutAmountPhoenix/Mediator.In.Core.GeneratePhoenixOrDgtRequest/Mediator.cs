using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.GeneratePhoenixOrDgtRequest.Models;

namespace Mediator.In.Core.GeneratePhoenixOrDgtRequest
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                if (isPod)
                {
                    OutputRequestModel outputRequest = OutputRequestModel.CreateRequest(dispatcherMessage, inputRequestModel);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.BLOCKACCOUNT", outputRequest.ToSafeJson());
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Dgt.Pod.CorePlatform.BlockAccount");
                }
                else
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.BlockDepositWithoutAmountPhoenix");
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

    }
}