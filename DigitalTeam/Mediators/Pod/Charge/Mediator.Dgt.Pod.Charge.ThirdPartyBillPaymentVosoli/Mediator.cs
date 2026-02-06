using Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli.Helpers;
using Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli.Models;
using Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Web;
using ServiceBus.ApiGateway.Core.Business.Models;


namespace Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli
{
    /// <summary>
    /// ESBDGT-894
    /// اطلاع رسانی پرداخت موفق قبض
    /// Successful Conditions : response.HasError = false
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodToken] },
                    { ConstVariables.Accept, ConstVariables.AcceptValue }
                };

                HeadersHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{billId}", inputRequest.BillId).Replace("{paymentId}", inputRequest.PaymentId);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Patch;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ThirdPartyBillPaymentVosoliResponseIsNull", (int)RsCodeTypes.UnknownError);

                var extraSuccessCode = dispatcherMessage.ApiOptions[Settings.SuccessCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                Message message = new Message();
                var isSuccess = false;

                if (dispatcherMessage.IsSuccessStatusCode && !response.HasError.GetValueOrDefault(true))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    isSuccess = true;
                }
                else if (response.HasError.GetValueOrDefault(true) && extraSuccessCode.Contains(response.ErrorCode.ToSafeString()))
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodChargeSource , response.ErrorCode.ToString());
                    isSuccess = true;
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodChargeSource, response.ErrorCode.ToSafeString());
                    isSuccess = false;
                }

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

            }
            catch (MediatorException ex)
            {
                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}