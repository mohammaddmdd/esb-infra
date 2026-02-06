using ResultData = Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels;
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Extensions;
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Helpers;
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models;
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Net;
using System;

//ESBEX-2875
namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.PostToken);
                if (string.IsNullOrEmpty(token))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(MediatorConst.GetTokenMediator);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    TimeSpan? expireTime = null;
                    if (dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.ExpireTime))
                    {
                        expireTime = CommonHelper.ConvertExpTimePatternToTimeSpan(dispatcherMessage.RequestHeaders[MediatorConst.ExpireTime].FirstOrDefault(), logger);
                        logger.MediatorOutFlowData($"ConvertExpTimePatternToTimeSpan. expireTime is:{expireTime}");
                    }

                    var cacheEnabled = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsUseCache).ToSafeBool();

                    var useCache = UseCache.WithOutCache;
                    if (cacheEnabled && dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.UseCache))
                    {
                        var useCacheValue = dispatcherMessage.RequestHeaders[MediatorConst.UseCache].FirstOrDefault();
                        var isCacheHeaderValid = Enum.TryParse(useCacheValue, true, out useCache) && Enum.IsDefined(typeof(UseCache), useCache);

                        if (!isCacheHeaderValid)
                            throw new MediatorException("UseCacheHeaderIsInvalid", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                            {
                                new ErrorItemWithValue()
                                {
                                    Code = (int)RsCodeType.InvalidValue,
                                    ParamName = MediatorConst.UseCache,
                                    ParamPath = MediatorConst.Headers,
                                    Values = new List<object>() { useCacheValue }
                                }
                            });
                    }

                    var body = dispatcherMessage.BodyBytes.ConvertToString();
                    var inputRequest = body.JsonDeserialize<InputRequest>();
                    logger.LogInformation($"ValidateInputReq, input:{inputRequest.ToSafeJson()}");
                    inputRequest.Validate();

                    var totalCount = inputRequest.PostCodes.Count();
                    var cachedCount = 0;

                    if (useCache == UseCache.WithCache || useCache == UseCache.OnlyCache)
                    {
                        var mainPostCodes = body.JsonDeserialize<InputRequest>().PostCodes;
                        logger.LogInformation("ExtractCachedPostalCodes");
                        var (CacheList, CacheDateTime) = await ExtractCachedPostalCodes(requestManager, inputRequest.PostCodes, mainPostCodes);
                        cachedCount = CacheList.Count;

                        //foreach (var item in CacheList)
                        //{
                        //    if (item["Succ"] != null)
                        //    {
                        //        item["IsSuccess"] = item["Succ"];
                        //        item.Remove("Succ");
                        //    }
                        //}

                        if (useCache == UseCache.OnlyCache || cachedCount == mainPostCodes.Count)
                        {
                            logger.MediatorInFlowData($"InputPostalCodesCount:{totalCount} Client:{dispatcherMessage.ClientId}");
                            logger.MediatorInFlowData($"CachedPostalCodesCount:{cachedCount} Client:{dispatcherMessage.ClientId}");
                            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

                            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            if (CacheList.Any())
                                dispatcherMessage.ResponseHeaders.Add(MediatorConst.CacheDateTime, new string[] { CacheDateTime.ToPersianDate() });

                            if (useCache == UseCache.OnlyCache)
                            {
                                var postMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.Source, "9040");
                                postMessage.RsCode = 9040;
                                var nonCachedPostCodes = inputRequest.PostCodes.Select(p => ConvertIntoJObject(p, postMessage)).ToList();
                                CacheList.AddRange(nonCachedPostCodes);

                                if (nonCachedPostCodes.Count == mainPostCodes.Count)
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                            }

                            dispatcherMessage.EndPointResponse = Result.Set(message, CacheList).ToJson();
                            dispatcherMessage.ResponseHeaders.Add("FromCache", new string[] { "true" });
                            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                            return;
                        }


                        dispatcherMessage.SetExtraValue(MediatorConst.CachedPostalCodes, CacheList);
                    }

                    logger.MediatorInFlowData($"InputPostalCodesCount:{totalCount} Client:{dispatcherMessage.ClientId}");
                    logger.MediatorInFlowData($"CachedPostalCodesCount:{cachedCount} Client:{dispatcherMessage.ClientId}");

                    var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                    var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                    CalculateHeader(dispatcherMessage, apiKey, pid, token);
                    dispatcherMessage.SetExtraValue(MediatorConst.UseCache, useCache);
                    dispatcherMessage.SetExtraValue(MediatorConst.ExpireTime, expireTime);
                    var outputRequest = OutputRequest.Set(inputRequest);
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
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
                if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await cacheService.DeleteKey(MediatorConst.PostToken);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(MediatorConst.GetTokenMediator);
                    return;
                }

                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("SitaadPostResponseIsInvalid", (int)RsCodeType.InvalidServerResponse);

                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()) ?? throw new MediatorException("SitaadPostResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var jObjectResultData = new List<JObject>();
                Message message = null;
                Result result;
                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var useCache = dispatcherMessage.GetExtraValue<UseCache>(MediatorConst.UseCache);

                        if (useCache == UseCache.WithCache)
                        {
                            var cachedResult = dispatcherMessage.GetExtraValue<List<JObject>>(MediatorConst.CachedPostalCodes);
                            if (cachedResult != null && cachedResult.Any())
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                jObjectResultData.AddRange(cachedResult);
                            }
                        }

                        if (response.Result.Data is null)
                        {
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.Source, response.Result.Status.StatusCode.ToSafeString());

                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                                message.FaMessage = response.Result.Status.Message;
                        }
                        else
                        {
                            if (response.Result.Data.ResCode == 0 && response.Result.Data.ResponseData != null && response.Result.Data.ResponseData.Any())
                            {
                                var expireTime = dispatcherMessage.GetExtraValue<TimeSpan?>(MediatorConst.ExpireTime);

                                if (expireTime == null)
                                {
                                    var expireInMinutes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.RedisExpireTime).ToSafeDouble();
                                    expireTime = TimeSpan.FromMinutes(expireInMinutes);
                                }
                                await SetResponseInCache(dispatcherMessage, requestManager, response, expireTime.GetValueOrDefault(), logger);

                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                jObjectResultData.AddRange(ConvertIntoJObjectList(response.Result.Data.ResponseData));
                            }
                            else if(response.Result.Data.ResponseData != null && response.Result.Data.ResponseData.Any())
                            {                               
                                jObjectResultData.AddRange(ConvertIntoJObjectList(response.Result.Data.ResponseData));

                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.Source, response.Result.Data.ResCode.ToString());
                                if (!string.IsNullOrWhiteSpace(response.Result.Data.ResMsg))
                                    message.FaMessage = response.Result.Data.ResMsg;                                
                            }
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.Source, response.Result.Data.ResCode.ToString());
                                if (!string.IsNullOrWhiteSpace(response.Result.Data.ResMsg))
                                    message.FaMessage = response.Result.Data.ResMsg;
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.Source, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                }

                result = Result.Set(message, jObjectResultData);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>()
                {
                    { "FromCache", new string[] { "false" } },
                };
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

        #region Private Methods

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey, string pid, string token)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey,apiKey },
                { MediatorConst.PackageId,pid },
                { MediatorConst.Token , token },
                { MediatorConst.ContentType,MediatorConst.JsonContentType }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private async Task<(List<JObject> CacheList, DateTime CacheDateTime)> ExtractCachedPostalCodes(IRequestManager requestManager, List<InputRequestPostCode> inputRequestPostCodes, List<InputRequestPostCode> mainPostCodes)
        {
            var cachedPostalCodes = new List<JObject>();
            var cacheDateTimeList = new List<DateTime>();
            foreach (var postCodeObj in mainPostCodes)
            {
                var redisKey = $"PostalCode:{postCodeObj.ClientRowID}:{postCodeObj.PostCode}";
                var cacheResult = await requestManager.GetCachedRequest(redisKey);
                if (!string.IsNullOrWhiteSpace(cacheResult?.Response))
                {
                    cacheDateTimeList.Add(cacheResult.CacheDateTime);
                    cachedPostalCodes.Add(cacheResult.Response.JsonDeserialize<JObject>());
                    inputRequestPostCodes.RemoveAll(p => p.PostCode == postCodeObj.PostCode && p.ClientRowID == postCodeObj.ClientRowID);
                }
            }

            return (cachedPostalCodes, cacheDateTimeList.Any() ? cacheDateTimeList.Min() : DateTime.MinValue);
        }

        private static JObject ConvertIntoJObject(InputRequestPostCode inputRequest, Message message)
        {
            if (inputRequest == null || message == null)
                return null;
            var response = EsbResponseData.Create(inputRequest, message);
            return JObject.FromObject(response);
        }

        private static List<JObject> ConvertIntoJObjectList(List<ResponseData> responseData)
        {
            var jObject = new List<JObject>();
            foreach (var item in responseData)
            {
                var resData = ResultData.Set(item);
                jObject.Add(JObject.FromObject(resData));
            }
            return jObject;
        }

        private static async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response, TimeSpan expireTime, ILogger logger)
        {
            try
            {
                if (response?.Result.Data?.ResponseData == null || !response.Result.Data.ResponseData.Any())
                    return;

                foreach (var data in response.Result.Data.ResponseData)
                {
                    logger.LogInformation("DataIs: " + data.ToSafeJson());

                    var postCodeData = data.ToSafeJson().JsonDeserialize<ResponseData>();
                    if (postCodeData.IsSuccess)
                    {
                        var cacheObj = new EsbCacheItemModel
                        {
                            CacheKey = $"PostalCode:{postCodeData.ClientRowID}:{postCodeData.Postcode}",
                            ExpireTime = expireTime,
                            RequestId = dispatcherMessage.RequestId,
                            EsbCacheItem = new EsbCacheItem
                            {
                                Response = data.ToSafeJson(),
                                CacheDateTime = DateTime.Now,
                                Content_Type = MediatorConst.JsonContentType,
                                StatusCode = HttpStatusCode.OK
                            }
                        };

                        await requestManager.SetRequestCache(cacheObj, dispatcherMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning("SetToCacheExc", ex);
            }
        }

        #endregion
    }
}