using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Helpers;
using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models;
using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Shared;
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

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName
{
    /// <summary>
    /// ESBDGT-396,ESBDGT-596
    /// استعلام نام بیمه شده و بیمه گذار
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
                    { "_token_", dispatcherMessage.ApiOptions[Settings.ApiToken] },
                    { "_token_issuer_", dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeadersHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Settings.ScProductId], dispatcherMessage.ApiOptions[Settings.ScApiKey]);

                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("InquiryInsuredNameResponseIsNull", (int)RsCodeTypes.UnknownError);

                MessageDto messageDto = new MessageDto();

                if (!string.IsNullOrWhiteSpace(response.Result?.Result))
                    messageDto = await SetResultOnValidResponse(requestManager, response, logger);
                else
                    messageDto = await SetResultOnInValidResponse(requestManager, response);

                Message message = messageDto.Message;

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, messageDto.InsuranceList).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private async Task<MessageDto> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
        {
            Message message = response.HasError.GetValueOrDefault(true)
                ? await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodPodiumSource, response.ErrorCode.ToSafeString())
                : await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
            return MessageDto.Create(message, null);
        }

        private async Task<MessageDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
        {
            List<ResponseInsurance> responseInsuranceList = null;
            Message message = new Message();
            try
            {
                var responseEnvelope = await response.Result?.Result.XmlDeserialize<ResponseEnvelope>();
                var ghabzResult = responseEnvelope?.Body?.ShenaseGhabzResponse?.ShenaseGhabzResult;
                if (!string.IsNullOrWhiteSpace(ghabzResult))
                {
                    responseInsuranceList = JsonConvert.DeserializeObject<List<ResponseInsurance>>(ghabzResult);
                    if (!(responseInsuranceList?.Any()).GetValueOrDefault(false))
                        responseInsuranceList = null;
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"InnerResponseIsNotDeserializable:{ex.Message}");
            }

            var insuranceData = responseInsuranceList?.FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(insuranceData?.InsuredNameFamily) && insuranceData?.StatusCode == "1")
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
            else
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.ResultIsInvalid);
                responseInsuranceList = null;
            }

            if (message.RsCode != (int)RsCodeTypes.SuccessResult)
            {
                if (!string.IsNullOrEmpty(insuranceData?.StatusMessage))
                    message.FaMessage = insuranceData.StatusMessage;
                else
                    message.FaMessage = insuranceData.Message;
            }


            return MessageDto.Create(message, responseInsuranceList);
        }
    }
}