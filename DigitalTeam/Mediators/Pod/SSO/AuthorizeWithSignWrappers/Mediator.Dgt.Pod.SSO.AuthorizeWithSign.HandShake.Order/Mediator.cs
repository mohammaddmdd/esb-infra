using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.HandShake.Order.Models;
using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.HandShake.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.HandShake.Order
{
    /// <summary>
    /// ESBDGT-712
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var deviceUid = dispatcherMessage.ApiOptions[Settings.DeviceUid];

                var handShakeInput = HandShakeInput.Create(deviceUid);
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.HandShakeMediator.ToUpper()}", handShakeInput.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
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