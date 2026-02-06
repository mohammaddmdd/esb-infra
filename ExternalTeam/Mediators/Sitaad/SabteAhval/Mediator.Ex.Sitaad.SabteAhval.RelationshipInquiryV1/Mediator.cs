using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Extensions;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Helpers;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Shared;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models;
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
using System.Net;

//ESBEX-3252, 3401
namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var keyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialKey);
                var keyhanUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var apiUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiUserName);
                var apiPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiPassword);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);

                TimeSpan? expireTime = null;
                if (dispatcherMessage.RequestHeaders.Any(x => x.Key.Equals(MediatorConst.ExpireTime, StringComparison.OrdinalIgnoreCase)))
                {
                    expireTime = CommonHelper.ConvertExpTimePatternToTimeSpan(dispatcherMessage.RequestHeaders[MediatorConst.ExpireTime].FirstOrDefault(), logger);
                    logger.MediatorOutFlowData($"ConvertExpTimePatternToTimeSpan. expireTime is:{expireTime}");
                }

                var cacheEnabled = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsUseCache).ToSafeBool();
                var useCache = UseCache.WithOutCache;
                if (cacheEnabled && dispatcherMessage.RequestHeaders.Any(x => x.Key.Equals(MediatorConst.UseCache, StringComparison.OrdinalIgnoreCase)))
                {
                    var useCacheValue = dispatcherMessage.RequestHeaders[MediatorConst.UseCache].FirstOrDefault();
                    var isCacheHeaderValid = Enum.TryParse(useCacheValue, true, out useCache) && Enum.IsDefined(typeof(UseCache), useCache);

                    if (!isCacheHeaderValid)
                        throw new MediatorException("UseCacheHeaderIsInvalid", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                        {
                            new()
                            {
                                Code = (int)RsCodeType.InvalidValue,
                                ParamName = MediatorConst.UseCache,
                                ParamPath = MediatorConst.Headers,
                                Values = new List<object>() { useCacheValue }
                            }
                        });

                    if (useCache == UseCache.WithCache || useCache == UseCache.OnlyCache)
                    {
                        var redisKey = $"{MediatorConst.CacheKey}:{inputRequest.PersonNin}";
                        var cacheResult = await requestManager.GetCachedRequest(redisKey);
                        if (!string.IsNullOrWhiteSpace(cacheResult?.Response))
                        {
                            
                            var responseHeaders = new Dictionary<string, string>
                            {
                                { MediatorConst.CacheDateTime, cacheResult.CacheDateTime.ToPersianDate()  },
                                { MediatorConst.FromCache,  "true" }
                            }; 
                            HeadersHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);

                            dispatcherMessage.SetExtraValue(MediatorConst.FromCache, "true");
                            dispatcherMessage.SetExtraValue(MediatorConst.CacheDateTime, cacheResult.CacheDateTime.ToPersianDate());

                            dispatcherMessage.EndPointResponse = cacheResult.Response.JsonDeserialize<Result>().ToSafeJson();

                            dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }
                        else
                        {
                            if (useCache == UseCache.OnlyCache)
                            {
                                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();

                                var responseHeaders = new Dictionary<string, string>
                                {
                                    { MediatorConst.CacheDateTime, DateTime.Now.ToPersianDate()  },
                                    { MediatorConst.FromCache,  "true" }
                                };
                                HeadersHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);

                                dispatcherMessage.SetExtraValue(MediatorConst.CacheDateTime, DateTime.Now.ToPersianDate());
                                dispatcherMessage.SetExtraValue(MediatorConst.FromCache, "true");
                                return;
                            }
                        }
                    }
                }

                dispatcherMessage.SetExtraValue(MediatorConst.UseCache, useCache);
                dispatcherMessage.SetExtraValue(MediatorConst.ExpireTime, expireTime);
                dispatcherMessage.SetExtraValue(MediatorConst.NationalCode, inputRequest.PersonNin);

                var outputRequest = OutputRequest.Create(apiUsername, apiPassword, keyhanUsername, keyhanSerialKey, inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CalculateHeaders(dispatcherMessage, pid, apiKey);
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadSabteAhvalResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(data.Errors) || !data.Status.Equals("OK", StringComparison.OrdinalIgnoreCase))
                                result = Result.Create(await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.Status));
                            else
                            {
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data);

                                if (dispatcherMessage.GetExtraValue<UseCache>(MediatorConst.UseCache) == UseCache.WithCache)
                                {
                                    var expireTime = dispatcherMessage.GetExtraValue<TimeSpan?>(MediatorConst.ExpireTime);
                                    if (expireTime is null)
                                    {
                                        var expireInMinutes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.RedisExpireTime).ToSafeDouble();
                                        expireTime = TimeSpan.FromMinutes(expireInMinutes);
                                    }

                                    var nationalCode = dispatcherMessage.GetExtraValue<long>(MediatorConst.NationalCode);
                                    await SetResponseInCache(dispatcherMessage, requestManager, nationalCode, result, expireTime.GetValueOrDefault(), logger);
                                }
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.Create(message);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                var responseHeaders = new Dictionary<string, string>
                {
                    { MediatorConst.FromCache,  "false" }
                };
                HeadersHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);

                dispatcherMessage.SetExtraValue(MediatorConst.FromCache, "false");
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string pid, string apiKey)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                    { MediatorConst.PackageId, pid},
                    { MediatorConst.ApiKey, apiKey},
                    { MediatorConst.ContentType, MediatorConst.JsonContentType},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, long nationalCode, Result result, TimeSpan expireTime, ILogger logger)
        {
            try
            {
                if (result?.ResultData?.Payload == null || !result.ResultData.Payload.AnyNotNull())
                    return;

                logger.LogInformation($"NationalId:{nationalCode}, Data:" + result.ToSafeJson());

                if (result.IsSuccess)
                {
                    var cacheObj = new EsbCacheItemModel
                    {
                        CacheKey = $"{MediatorConst.CacheKey}:{nationalCode}",
                        ExpireTime = expireTime,
                        RequestId = dispatcherMessage.RequestId,
                        EsbCacheItem = new EsbCacheItem
                        {
                            Response = result.ToSafeJson(),
                            CacheDateTime = DateTime.Now,
                            Content_Type = MediatorConst.JsonContentType,
                            StatusCode = HttpStatusCode.OK
                        }
                    };

                    await requestManager.SetRequestCache(cacheObj, dispatcherMessage);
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
