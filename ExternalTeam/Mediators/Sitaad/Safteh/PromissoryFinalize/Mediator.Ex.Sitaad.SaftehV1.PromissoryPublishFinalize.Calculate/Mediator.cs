using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Shared;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Models;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculate.Models;

//ESBEX-3795
namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transferSatnaResponseStr = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.TransferSatnaRequest}");

                if (string.IsNullOrWhiteSpace(transferSatnaResponseStr))
                    throw new MediatorException("TransferSatnaResponseIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = transferSatnaResponseStr.JsonDeserialize<InputRequest>() ?? throw new MediatorException("TransferSatnaResponseIsNull", (int)RsCodeType.UnknownError);

                if (!inputRequest.IsSuccess)
                {
                    var result = Result.Set(inputRequest);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var promissoryPublishOutputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishFinalize}")?.JsonDeserialize<PromissoryPublishOutputRequest>();

                    var paymentId = string.IsNullOrWhiteSpace(inputRequest.UserReferenceNumber) ? dispatcherMessage.GetExtraValue<string>(MediatorConst.PaymentId) :
                                    inputRequest.UserReferenceNumber.Length > 20
                                    ? inputRequest.UserReferenceNumber.Substring(0, 20)
                                    : inputRequest.UserReferenceNumber;

                    promissoryPublishOutputRequest.PaymentId = paymentId.ToSafeLong();
                    dispatcherMessage.SetExtraValue(MediatorConst.SitaadSaftehV1PaymentId, promissoryPublishOutputRequest.PaymentId.ToSafeString());
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishFinalize}", promissoryPublishOutputRequest.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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