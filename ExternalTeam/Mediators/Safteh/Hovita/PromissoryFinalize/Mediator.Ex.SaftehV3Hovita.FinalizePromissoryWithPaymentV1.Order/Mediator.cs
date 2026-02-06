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
using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPaymentV1.Order.Shared;
using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPaymentV1.Order.Models;

namespace Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPaymentV1.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.Validate(requestManager, dispatcherMessage);

                var dataToBeDisplayed = string.Empty;
                if (string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) && dispatcherMessage.StaticValues.TryGetValue(MediatorConst.DisplayData, out var ssoDisplayData) && !string.IsNullOrWhiteSpace(ssoDisplayData))
                    dataToBeDisplayed = ssoDisplayData;

                var outputRequest = OutputRequest.Create(inputRequest, dataToBeDisplayed);
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BankSign}", outputRequest.ToSafeJson());

                var paymentId = await cacheService.QueuePopAsync<long>(MediatorConst.SaftehV3Hovita);
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaPaymentId, paymentId.ToSafeString());
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaUnSignedPdf, inputRequest.SignedPdf);
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaRequestId, inputRequest.RequestId);
                dispatcherMessage.SetExtraValue(MediatorConst.HovitaPromissoryId, "0");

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
