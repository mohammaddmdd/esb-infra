using Mediator.Ex.Cms.Sahand.Idv.Helpers;
using Mediator.Ex.Cms.Sahand.Idv.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.Cms.Sahand.Idv.Enums;
using Mediator.Ex.Cms.Sahand.Idv.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Net;

//ESBEX-4078
namespace Mediator.Ex.Cms.Sahand.Idv
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>("DecryptedRequest");

                logger.LogInformation($"*** DecryptedRequest Get ExtraValue : {body}");

                body = !string.IsNullOrEmpty(body) ? body : dispatcherMessage.BodyBytes.ConvertToString();

                logger.LogInformation($"*** Body Is : {body}");

                var inputRequest = body?.JsonDeserialize<InputRequest>();
                logger.LogInformation($"*** InputRequest Is : {inputRequest.ToSafeJson()}");
                var errorList = inputRequest.Validate();

                var cardInfo = inputRequest.EncCardInfo?.JsonDeserialize<CardInfoInputRequest>();
                logger.LogInformation($"*** CardInfo Is : {cardInfo.ToSafeJson()}");
                cardInfo.Validate(errorList);

                if (errorList.Any())
                {
                    dispatcherMessage.EndPointResponse = FailedResult.CreateFailed((int)Status.BusinessFailed, "", errorList).ToJson();
                    dispatcherMessage.ContentType = "application/json";
                    return;
                }

                var outputRequest = OutputRequest.Create("emvIdentificationAndVerification",
                    dispatcherMessage.ApiOptions["CMSHttpUsername"],
                    dispatcherMessage.ApiOptions["CMSHttpPassword"],
                    inputRequest, cardInfo);

                logger.LogInformation($"*** OutputRequest Is : {outputRequest.ToSafeJson()}");

                var bankName = CommonHelper.GetConfig(dispatcherMessage, "BankName");

                if (bankName.Equals("pasargad", StringComparison.OrdinalIgnoreCase))
                    if (CheckIsPod(dispatcherMessage, cardInfo.Pan.ToSafeString()))
                    {
                        dispatcherMessage.EndPointModel.EndPointUri = CommonHelper.GetConfig(dispatcherMessage, "PodCmsUrl");
                        dispatcherMessage.SetExtraValue("IsPod", true);
                    }

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.SetExtraValue("InputRequest", inputRequest);
                dispatcherMessage.SetExtraValue("CardInfo", cardInfo);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException ex)
            {
                logger.MediatorInFlowCatch($"*** MediatorException In IDV : {ex.Message}");
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage;
                dispatcherMessage.EndPointResponse = FailedResult.CreateFailed((int)Status.BusinessFailed, message, new List<FailedResultData>() { FailedResultData.Set(ErrorCode.INVALID_JSON.ToString(), "", "") }).ToJson();
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"*** Exception In IDV : {ex.Message} ");
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage;
                dispatcherMessage.EndPointResponse = FailedResult.CreateFailed((int)Status.BusinessFailed, message, new List<FailedResultData>() { FailedResultData.Set(ErrorCode.INVALID_JSON.ToString(), "", "") }).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                        throw new BusinessExceptionHandler(Status.InternalServerError, 0, ErrorCode.MISMATCH_DATA, "EndPointResponse Null");

                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();

                    var message = await requestManager.GetThirdPartyResultMessages("SahandCMS", $"{response.RsCode}-{response.InputData}"?.Trim('-'));

                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = SuccessResult.CreateSuccess(message, response).ToJson();
                        var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                        if (isPod)
                        {
                            var redisExpireTime = CommonHelper.GetConfig(dispatcherMessage, "Ex-Sahand-RedisExpireTimeSec", "20").ToSafeInt();

                            var date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffffff");
                            var cacheKey = $"IdvPod:{response.UniqueReference}";

                            logger.LogInformation($"IsPod request.setInCache key: {cacheKey} value:{date}");

                            var expiresInSec = TimeSpan.FromSeconds(redisExpireTime);
                            await cacheService.SetAsync(cacheKey, date, expiresInSec);
                        }
                    }
                    else
                    {
                        var code = ErrorCode.MISMATCH_DATA.ToString();
                        var status = (int)Status.BusinessFailed;
                        var propertyName = string.Empty;
                        object propertyValue = null;
                        var errorList = new List<FailedResultData>();


                        if (message.RsCode != 0)
                        {
                            var inputRequest = dispatcherMessage.GetExtraValue<InputRequest>("InputRequest");
                            var cardInfo = dispatcherMessage.GetExtraValue<CardInfoInputRequest>("CardInfo");
                            var mappedProperty = PropertyMapHelper.Map(inputRequest, cardInfo).FirstOrDefault(p => string.Equals(p.Key, response.InputData, StringComparison.OrdinalIgnoreCase)).Value;

                            if (mappedProperty != null)
                            {
                                propertyName = mappedProperty.Value.Key;
                                propertyValue = mappedProperty.Value.Value;
                            }

                            var msgPatrs = message.Title.Split("_CBISahand");
                            code = msgPatrs.FirstOrDefault();
                            status = msgPatrs.LastOrDefault().ToSafeInt();
                        }
                        errorList.Add(FailedResultData.Set(code, message.FaMessage, propertyName, propertyValue));
                        message.FaMessage = !string.IsNullOrWhiteSpace(response.Message) ? response.Message : message.FaMessage;
                        dispatcherMessage.EndPointResponse = FailedResult.CreateFailed(status, message.FaMessage, errorList).ToJson();
                    }
                }
                else if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.RequestTimeout)
                    throw new BusinessExceptionHandler(Status.Timeout, 804, ErrorCode.REQUEST_EXPIRED, $"ResponseStatus:{dispatcherMessage.StatusCode}");
                else
                    throw new BusinessExceptionHandler(Status.InternalServerError, 0, ErrorCode.MISMATCH_DATA, $"ResponseStatus:{dispatcherMessage.StatusCode}");
            }
            catch (BusinessExceptionHandler be)
            {
                logger.LogWarning(be.Message);
                var message = (await requestManager.GetResultMessageByRsCode(be.RsCode)).FaMessage;
                dispatcherMessage.EndPointResponse = FailedResult.CreateFailed((int)be.Status, message, new List<FailedResultData>() { FailedResultData.Set(be.ErrorCode.ToString(), "", "") }).ToJson();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage;
                dispatcherMessage.EndPointResponse = FailedResult.CreateFailed((int)Status.InternalServerError, message, new List<FailedResultData>() { FailedResultData.Set(ErrorCode.MISMATCH_DATA.ToString(), "", "") }).ToJson();
            }
            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethod
        private static bool CheckIsPod(DispatcherMessage dispatcherMessage, string pan)
        {
            var podNumbers = CommonHelper.GetConfig(dispatcherMessage, "PodProductList");
            return podNumbers.SplitString(",").ToList().Exists(a => a.Equals(pan.Substring(6, 2)));
        }
        #endregion
    }
}
