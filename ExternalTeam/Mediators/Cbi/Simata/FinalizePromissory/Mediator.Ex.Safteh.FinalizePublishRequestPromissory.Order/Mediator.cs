using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Order.Models;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Order.Models.SubModels;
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

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var notificationRequestModel = await dispatcherMessage.DeserializeBody<NotificationInputRequest>();
                var installmentPaymentRequestModel = notificationRequestModel.Body.JsonDeserialize<InputRequest>();
                dispatcherMessage.BodyBytes = installmentPaymentRequestModel.ToJson().ConvertToBytes();
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}