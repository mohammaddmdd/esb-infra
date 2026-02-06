using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Dgt.PodDgt.InquiryDebit.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResultModels;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;
using HeaderHelper = Mediator.Dgt.PodDgt.InquiryDebit.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using Mediator.Dgt.PodDgt.InquiryDebit.Shared;

namespace Mediator.Dgt.PodDgt.InquiryDebit
{
    public class Mediator : IMediator
    {
        /// <summary>
        /// ESBDGT-623
        /// استعلام بدهی مشترک تله کیش
        /// </summary>
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.UrlEncodeParams = OutputRequest.Set(inputRequest,
                                                        dispatcherMessage.StaticValues["ScProductIdInquiryDebit"],
                                                        dispatcherMessage.ApiOptions["PodDgtTeleKishScApiKey"]
                                                        );

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions["PodDgtToken"] },
                    { "_token_issuer_", dispatcherMessage.StaticValues["PodDgtTokenIssuer"] }
                };

                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                InquiryDebitViewModel inquiryDebitResult = new InquiryDebitViewModel();

                if (response == null)
                    throw new MediatorException("PodDgtResponseIsNull", 0);

                if (string.IsNullOrWhiteSpace(response.Result?.Result))
                {
                    inquiryDebitResult = await SetResultOnInValidResponse(requestManager, response);
                    inquiryDebitResult.Response = response;
                    inquiryDebitResult.InquiryDebit = null;
                }

                else
                    inquiryDebitResult = await SetResultOnValidInquiryDebitResponse(dispatcherMessage, requestManager, response, logger);

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = Result.Set(inquiryDebitResult.Message, inquiryDebitResult.Response, inquiryDebitResult.InquiryDebit).ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods
        private async Task<InquiryDebitViewModel> SetResultOnValidInquiryDebitResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response, ILogger logger)
        {
            ResponseInquiryDebit inquiryDebit = null;
            Message message = null;
            try
            {
                inquiryDebit = JsonConvert.DeserializeObject<ResponseInquiryDebit>(response.Result?.Result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"PodInquiryDebitResponseIsNotDeserializeAble{ex.Message}");
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
            }
            bool innerDataIsSuccessful = (!string.IsNullOrEmpty(inquiryDebit?.InquiryDebitResult?.ResponseType) && inquiryDebit.InquiryDebitResult.ResponseType.ToSafeLong() == 0);

            if (!response.HasError.GetValueOrDefault(true) && innerDataIsSuccessful)//success --> set correct message
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
            else
            {//response is false
                if (!response.HasError.GetValueOrDefault(true) && !(innerDataIsSuccessful))
                {//pod response is true ,thirdparty is false
                    if (string.IsNullOrWhiteSpace(inquiryDebit?.InquiryDebitResult?.ResponseType))
                    {//pod response is true ,thirdparty is false and no result to map message
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    }
                    else
                    {//pod response is true ,thirdparty is false --> there is result to set correct message
                        message = await requestManager.GetThirdPartyResultMessages("PodTelekish", inquiryDebit?.InquiryDebitResult?.ResponseType);
                        if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(inquiryDebit?.InquiryDebitResult?.ResponseDesc))
                            message.FaMessage = inquiryDebit?.InquiryDebitResult?.ResponseDesc;
                    }
                }
                else
                {//pod response is false , no thirdparty response --> set correct message
                    message = await requestManager.GetThirdPartyResultMessages("PodIpg", response.ErrorCode);
                    if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                }
            }
            InquiryDebitViewModel endpointResult = new InquiryDebitViewModel() { Response = response, Message = message, InquiryDebit = inquiryDebit?.InquiryDebitResult };
            return endpointResult;
        }

        private async Task<InquiryDebitViewModel> SetResultOnInValidResponse(IRequestManager requestManager, Response response)
        {
            Message message = response.HasError.GetValueOrDefault(true)
                ? await requestManager.GetThirdPartyResultMessages("PodIpg", response.ErrorCode.ToSafeString())
                : await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
            return InquiryDebitViewModel.Create(message, response.ErrorCode.ToSafeString(), response.Message);
        }

        #endregion
    }
}

