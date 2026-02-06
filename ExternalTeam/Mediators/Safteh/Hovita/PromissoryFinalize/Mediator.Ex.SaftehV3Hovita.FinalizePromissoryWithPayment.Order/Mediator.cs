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
using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Order.Shared;
using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Order.Models;

//ESBEX-2795
namespace Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.Validate(requestManager, dispatcherMessage);
                                
                var paymentId = await cacheService.QueuePopAsync<long>(MediatorConst.SaftehV3Hovita);
                var outputRequest = OutputRequest.Create(inputRequest, paymentId);
                
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishTemporary}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaPaymentId, paymentId.ToSafeString());
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaRequestId, inputRequest.RequestId);
                dispatcherMessage.SetExtraValue(MediatorConst.DataToBeDisplayed, inputRequest.DataToBeDisplayed);

                dispatcherMessage.IsPreMediationStep = true;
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
    }
}