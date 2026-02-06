using Mediator.Dgt.Pod.Podium.GasBillInquiry.Helpers;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Shared;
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

namespace Mediator.Dgt.Pod.Podium.GasBillInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions["PodToken"] },
                    { "_token_issuer_", dispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-TokenIssuer"] }
                };

                HeadersHelper.AddHeaders(dispatcherMessage, header);
                dispatcherMessage.UrlEncodeParams = OutputRequest.CreateRequest(inputRequest.Key, dispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-ScProductId"],
                                                                     dispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-ScApiKey"], "json");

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
                    throw new MediatorException("GasBillInquiryResponseIsNull", (int)RsCodeTypes.UnknownError);

                GasBillInquiryDto gasBillInquiryDto = new GasBillInquiryDto();

                if (string.IsNullOrWhiteSpace(response.Result?.Result))
                    gasBillInquiryDto = await SetResultOnInValidResponse(requestManager, response);
                else
                    gasBillInquiryDto = await SetResultOnValidResponse(requestManager, response, logger);

                var duplicateCodes = dispatcherMessage.StaticValues["GasBillInquiryDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    gasBillInquiryDto.Message.FaMessage = response.Message.ToSafeString();

                if (gasBillInquiryDto.Message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    gasBillInquiryDto.Message.FaMessage = response.Message;

                var isSuccess = gasBillInquiryDto?.Message.RsCode == (int)RsCodeTypes.SuccessResult || gasBillInquiryDto?.Message.RsCode == (int)RsCodeTypes.RecordNotFound;
                dispatcherMessage.EndPointResponse = Result.Create(gasBillInquiryDto?.Message, response, gasBillInquiryDto?.InnerResult, isSuccess).ToSafeJson();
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

        private async Task<GasBillInquiryDto> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
        {
            Message message = response.HasError.GetValueOrDefault(true)
                ? await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode)
                : await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
            return new GasBillInquiryDto() { Message = message, InnerResult = null };
        }

        private async Task<GasBillInquiryDto> SetResultOnValidResponse(IRequestManager requestManager, Response response, ILogger logger)
        {
            ResponseInnerResult responseInnerResult = null;
            Message message = null;

            try
            {
                responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"{"GasBillInquiryResponseIsNotDeserializable"}{ex.Message}");
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
            }

            if (responseInnerResult != null) //  response.Result?.Result is not JsonString 
                if (!response.HasError.GetValueOrDefault(true))
                {
                    if (responseInnerResult?.Envelope?.Body != null)
                    {
                        if (responseInnerResult?.Envelope?.Body?.NigcBillWSResponse?.NigcBillWSResult != null)
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                        else
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                    }
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);

            return new GasBillInquiryDto() { Message = message, InnerResult = responseInnerResult };
        }
    }
}
