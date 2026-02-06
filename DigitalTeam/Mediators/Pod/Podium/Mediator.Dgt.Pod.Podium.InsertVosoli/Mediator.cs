using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Pod.Podium.InsertVosoli.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.Podium.InsertVosoli
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var hasError = false;
                var rsCode = PodRsCodeType.SystemError;

                if (inputRequest.Bank?.Length != 2 || inputRequest.Bank?.ToSafeDigit() != inputRequest.Bank)
                {
                    rsCode = PodRsCodeType.BankCodeNotFound;
                    hasError = true;
                }

                if (!hasError && (inputRequest.BillId?.Length != 13 || inputRequest.BillId?.ToSafeDigit() != inputRequest.BillId || inputRequest.BillId.Substring(0, 1) == "0"))
                {
                    rsCode = PodRsCodeType.InvalidBillIdentification;
                    hasError = true;
                }

                if (!hasError && (inputRequest.PaymentId?.Length > 13 || inputRequest.PaymentId?.ToSafeDigit() != inputRequest.PaymentId))
                {
                    rsCode = PodRsCodeType.SystemError;
                    hasError = true;
                }

                if (!hasError && (inputRequest.RefCode?.Length > 6 || inputRequest.RefCode?.ToSafeDigit() != inputRequest.RefCode))
                {
                    rsCode = PodRsCodeType.SystemError;
                    hasError = true;
                }

                if (!hasError && (inputRequest.Branch?.Length > 6 || inputRequest.Branch?.ToSafeDigit() != inputRequest.Branch))
                {
                    rsCode = PodRsCodeType.InvalidBranchCode;
                    hasError = true;
                }

                if (!hasError && (inputRequest.ChannelType?.Length != 2 || inputRequest.ChannelType?.ToSafeDigit() != inputRequest.ChannelType) ||
                    !Enum.IsDefined(typeof(Channeltype), inputRequest.ChannelType.ToSafeInt()))
                {
                    rsCode = PodRsCodeType.InvalidPaymentMethodCode;
                    hasError = true;
                }

                if (!hasError && (inputRequest.PayDate?.Length != 6 || inputRequest.PayDate?.ToSafeSepahDate() != inputRequest.PayDate))
                {
                    rsCode = PodRsCodeType.InvalidPaymentDate;
                    hasError = true;
                }

                if (!hasError && (inputRequest.SendDate?.Length != 6 || inputRequest.SendDate?.ToSafeSepahDate() != inputRequest.SendDate))
                {
                    rsCode = PodRsCodeType.InvalidBankSubmissionDate;
                    hasError = true;
                }

                if (hasError)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("DgtPodiumInsertVosoliSource", ((int)rsCode).ToString());
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    return;
                }

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions[Settings.Token]},
                    { "_token_issuer_", dispatcherMessage.ApiOptions[Settings.TokenIssuer]}
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Settings.ScProductId],
                    dispatcherMessage.ApiOptions[Settings.ScApiKey]);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("InsertVosoliIsNull", (int)RsCodeTypes.UnknownError);

                Message message = null;
                if (response.HasError.GetValueOrDefault(true))
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);
                else
                {
                    if (string.IsNullOrWhiteSpace(response.Result?.Result))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                    else
                    {
                        ResponseInnerResult responseInnerResult = null;
                        try
                        {
                            responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
                        }
                        catch (Exception ex)
                        {
                            logger.LogWarning($"InsertVosoliResponseIsNotDeserializeable:{ex.Message}");
                            throw;
                        }

                        message = await SetMessage(responseInnerResult, requestManager);
                    }
                }

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (response.HasError.GetValueOrDefault(true) && duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private async Task<Message> SetMessage(ResponseInnerResult responseInnerResult, IRequestManager requestManager)
        {
            Message message;
            if (responseInnerResult?.Envelope?.Body?.InsertVirtualVosoliResponse?.InsertVirtualVosoliResult?.String == null ||
                !responseInnerResult.Envelope.Body.InsertVirtualVosoliResponse.InsertVirtualVosoliResult.String.Any() ||
                string.IsNullOrWhiteSpace(responseInnerResult.Envelope.Body.InsertVirtualVosoliResponse.InsertVirtualVosoliResult.String[0]))
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
            }
            else
            {
                if (responseInnerResult.Envelope.Body.InsertVirtualVosoliResponse.InsertVirtualVosoliResult.String[0] == ((int)PodRsCodeType.Success).ToSafeString())
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                else
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodiumInsertVosoliSource", responseInnerResult.Envelope.Body.InsertVirtualVosoliResponse.InsertVirtualVosoliResult.String[0]);
            }

            return message;
        }
    }
}