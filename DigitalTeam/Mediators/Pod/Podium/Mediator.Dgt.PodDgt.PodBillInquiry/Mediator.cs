using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Mediator.Dgt.PodDgt.PodBillInquiry.Shared;
using Mediator.Dgt.PodDgt.PodBillInquiry.Helper;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Dgt.PodDgt.PodBillInquiry
{
    /// <summary>
    /// ESBDGT-7 , ESBDGT-363 , ESBDGT-490
    /// فراخوانی سرویس استعلام شماره موبایل همراه اول ازپاد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.ValidateRequest(dispatcherMessage.StaticValues[ConstVariables.DrivingOffense]);

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.PodPodiumToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.StaticValues[Settings.PodPodiumTokenIssuer] },
                    { ConstVariables.KeyAuthorization, dispatcherMessage.GetExtraValue<string>(ConstVariables.PodDgtAuth)},
                    { ConstVariables.BankCode, dispatcherMessage.ApiOptions[Settings.BankCode]},
                    { ConstVariables.BranchCode, dispatcherMessage.ApiOptions[Settings.BranchCode] }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.UrlEncodeParams = OutputRequest.Set(inputRequest,
                                                        body,
                                                        dispatcherMessage.StaticValues[ConstVariables.ValueScProductId],
                                                        dispatcherMessage.ApiOptions[ConstVariables.ValueScApiKey]
                                                        );
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("PodBillInquiryResponseIsNull", (int)RsCodeType.UnknownError);

                Message message;
                ResponseInnerResult billInquiryData = null;

                if (response.HasError.GetValueOrDefault(true))
                {
                    message = await requestManager.GetThirdPartyResultMessages("PodIpg", response.ErrorCode.ToSafeString());

                    var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                        message.FaMessage = response.Message.ToSafeString();

                    if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                }
                else if (string.IsNullOrEmpty(response.Result?.Result))
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                else
                {
                    try
                    {
                        billInquiryData = JsonConvert.DeserializeObject<ResponseInnerResult>(response.Result.Result);
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning($"PodBillInquiryIsNotDeserializeable:{ex.Message}");
                    }
                    if (billInquiryData?.Status == null)
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    else if (billInquiryData.Status == 0)
                    {
                        var hasNoBillInquiry = string.IsNullOrWhiteSpace(billInquiryData?.Data?.BillId) && string.IsNullOrWhiteSpace(billInquiryData?.Data?.PayId) && string.IsNullOrWhiteSpace(billInquiryData?.Data?.Amount.ToSafeString());
                        if (hasNoBillInquiry)
                            billInquiryData = null;
                        message = await requestManager.GetResultMessageByRsCode(hasNoBillInquiry ? (int)RsCodeType.BillAlreadyPaid : (int)RsCodeType.SuccessResult);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("PodBillInquiry", billInquiryData.Status.ToSafeString());

                        if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(billInquiryData.Message))
                            message.FaMessage = billInquiryData.Message;
                    }
                }
                var isSuccess = (message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.BillAlreadyPaid);
                dispatcherMessage.EndPointResponse = Result.Create(message, response, billInquiryData, isSuccess).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}







