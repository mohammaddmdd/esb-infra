using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Helpers;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Shared;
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

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli
{
    /// <summary>
    /// سرویس ثبت آنی ، وصول قبوض ناجی
    /// ESBDGT-139
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var (success, rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InValidTransactionId", rsCode, new List<ErrorItemWithValue>()
                    {
                        new ErrorItemWithValue { Code = rsCode, ParamName = "TransactionId", ParamPath = "TransactionId", Values = null }
                    });

                var header = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions[Settings.Token] },
                    { "_token_issuer_",dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, header);
                dispatcherMessage.UrlEncodeParams = OutputRequest.CreateRequest(inputRequest
                                                                                , dispatcherMessage.ApiOptions[Settings.ScProductId]
                                                                                , dispatcherMessage.ApiOptions[Settings.ScApiKey]
                                                                                , dispatcherMessage.ApiOptions[Settings.BankCode]
                                                                                , dispatcherMessage.ApiOptions[Settings.ResponseType]);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentType;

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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("NajaInsertVirtualVosoliResponseIsNull", (int)RsCodeTypes.UnknownError);

                var najaInsertVosoliDto = string.IsNullOrWhiteSpace(response.Result?.Result)
                    ? await SetResultOnInValidResponse(requestManager, response)
                    : await SetResultOnValidResponse(requestManager, logger, response);

                Message message = najaInsertVosoliDto.Message;

                var duplicateCodes = dispatcherMessage.StaticValues[najaInsertVosoliDto.Provider.DuplicateSourceCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(najaInsertVosoliDto.Provider.ErrorCode.ToSafeString()))
                    message.FaMessage = najaInsertVosoliDto.Provider.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(najaInsertVosoliDto.Provider.Message))
                    message.FaMessage = najaInsertVosoliDto.Provider.Message;

                var isSuccess = (message?.RsCode == (int)RsCodeTypes.SuccessResult || message?.RsCode == (int)RsCodeTypes.RepeatedRecord);
                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private async Task<NajaInsertVosoliDto> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
        {
            var message = response.HasError.GetValueOrDefault(true)
                ? await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode)
                : await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);

            return NajaInsertVosoliDto.Create(message, response?.ErrorCode, Settings.PodiumDuplicateCodes, response?.Message);
        }

        private async Task<NajaInsertVosoliDto> SetResultOnValidResponse(IRequestManager requestManager, ILogger logger, Response response)
        {
            NajaInsertVosoliDto najaInsertVosoliDto = new NajaInsertVosoliDto();
            ResponseInnerResult responseInnerResult = null;
            Message message;

            try
            {
                responseInnerResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"NajaInsertVirtualVosoliIsNotDeserializeable:{ex.Message}");
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);
                najaInsertVosoliDto = NajaInsertVosoliDto.Create(message, response?.ErrorCode, Settings.PodiumDuplicateCodes, response?.Message);
            }

            if (responseInnerResult != null)
            {
                if (!response.HasError.GetValueOrDefault(true))
                {
                    if (responseInnerResult?.Envelope?.Body?.Fault != null)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.FaultError);
                        najaInsertVosoliDto = NajaInsertVosoliDto.Create(message, "faultstring", Settings.NajaDuplicateCodes, string.Empty);
                    }
                    else
                    {
                        var najaVosooliResponse = responseInnerResult?.Envelope?.Body?.AddInfoResponse?.Return;

                        if (najaVosooliResponse != null)
                        {
                            if (najaVosooliResponse.ErrorCode.ToSafeInt() == (int)PodRsCodeType.NajaSuccessfullCode && response.Result.StatusCode == (int)PodRsCodeType.Successfull)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);

                            else if (najaVosooliResponse.ErrorCode.ToSafeInt() == (int)PodRsCodeType.RepeatedCode && response.Result.StatusCode == (int)PodRsCodeType.StatusRepeatedCode)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RepeatedRecord);

                            else
                                message = await requestManager.GetThirdPartyResultMessages("DgtNajaInsertVosoliSource", najaVosooliResponse.ErrorCode);
                        }
                        else
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);

                        najaInsertVosoliDto = NajaInsertVosoliDto.Create(message, najaVosooliResponse?.ErrorCode, Settings.NajaDuplicateCodes, najaVosooliResponse?.Message);
                    }
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodPodiumSource", response.ErrorCode);
                    najaInsertVosoliDto = NajaInsertVosoliDto.Create(message, response?.ErrorCode, Settings.PodiumDuplicateCodes, response?.Message);
                }
            }

            return najaInsertVosoliDto;
        }
    }
}