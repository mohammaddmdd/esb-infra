using System;
using System.Net;
using System.Text;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Post.GetAddessByPostCodeVer02.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Post.GetAddessByPostCodeVer02.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Post.GetAddessByPostCodeVer02.Models.SubModels;
using HeaderHelper = Mediator.Post.GetAddessByPostCodeVer02.Helpers.HeaderHelper;

namespace Mediator.Post.GetAddessByPostCodeVer02
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>("PostToken");
                if (string.IsNullOrEmpty(token))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Post.GetToken");
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    TimeSpan? expireTime = null;
                    if (dispatcherMessage.RequestHeaders.ContainsKey("ExpireTime"))
                        expireTime = ConvertExpTimePatternToTimeSpan(dispatcherMessage.RequestHeaders["ExpireTime"].FirstOrDefault(), logger);

                    var cacheEnabled = CommonHelper.GetConfig(dispatcherMessage,"Ex-GetAddessByPostCodeVer02-UseCache").ToSafeBool();
                    var useCache = UseCache.WithOutCache;
                    if (cacheEnabled && dispatcherMessage.RequestHeaders.ContainsKey("UseCache"))
                    {
                        var useCacheValue = dispatcherMessage.RequestHeaders["UseCache"].FirstOrDefault();
                        var isCacheHeaderValid = Enum.TryParse(useCacheValue, true, out useCache) && Enum.IsDefined(typeof(UseCache), useCache);

                        if (!isCacheHeaderValid)
                            throw new MediatorException("UseCacheHeaderIsInvalid", 1038, new List<ErrorItemWithValue>()
                            {
                                new ErrorItemWithValue()
                                {
                                    Code = 1194,
                                    ParamName = "UseCache",
                                    ParamPath = "Headers",
                                    Values = new List<object>() { useCacheValue }
                                }
                            });
                    }

                    var body = dispatcherMessage.BodyBytes.ConvertToString();
                    var inputRequest = body.JsonDeserialize<InputRequest>();
                    inputRequest.Validate();

                    var totalCount = inputRequest.PostCodes.Count();
                    var cachedCount = 0;

                    if (useCache == UseCache.WithCache || useCache == UseCache.OnlyCache)
                    {
                        var mainPostCodes = body.JsonDeserialize<InputRequest>().PostCodes;
                        var (CacheList, CacheDateTime) = await ExtractCachedPostalCodes(requestManager, inputRequest.PostCodes, mainPostCodes);
                        cachedCount = CacheList.Count;

                        if (useCache == UseCache.OnlyCache || cachedCount == mainPostCodes.Count)
                        {
                            logger.MediatorInFlowData($"InputPostalCodesCount:{totalCount} Client:{dispatcherMessage.ClientId}");
                            logger.MediatorInFlowData($"CachedPostalCodesCount:{cachedCount} Client:{dispatcherMessage.ClientId}");
                            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

                            var message = await requestManager.GetResultMessageByRsCode(1);
                            if (CacheList.Any())
                                dispatcherMessage.ResponseHeaders.Add("CacheDateTime", new string[] { GetLongPersianDate(CacheDateTime) });

                            if (useCache == UseCache.OnlyCache)
                            {
                                var postMessage = await requestManager.GetThirdPartyResultMessages("Post", "9040");
                                postMessage.RsCode = 9040;
                                var nonCachedPostCodes = inputRequest.PostCodes.Select(p => ConvertIntoJObject(p, postMessage)).ToList();
                                CacheList.AddRange(nonCachedPostCodes);

                                if (nonCachedPostCodes.Count == mainPostCodes.Count)
                                    message = await requestManager.GetResultMessageByRsCode(1122);
                            }

                            dispatcherMessage.EndPointResponse = Result.Set(message, CacheList).ToJson();
                            dispatcherMessage.ResponseHeaders.Add("FromCache", new string[] { "true" });
                            dispatcherMessage.ContentType = "application/json";
                            return;
                        }

                        dispatcherMessage.SetExtraValue("CachedPostalCodes", CacheList);
                    }

                    logger.MediatorInFlowData($"InputPostalCodesCount:{totalCount} Client:{dispatcherMessage.ClientId}");
                    logger.MediatorInFlowData($"CachedPostalCodesCount:{cachedCount} Client:{dispatcherMessage.ClientId}");

                    var gsbAuth = $"{CommonHelper.GetConfig(dispatcherMessage,"GsbServiceAuthUserName")}:{CommonHelper.GetConfig(dispatcherMessage,"GsbServiceAuthPassword")}";

                    var reqHeaders = new Dictionary<string, string>{
                             { "Authorization", $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes(gsbAuth))}"},
                             { "Token",token } };

                    HeaderHelper.AddHeaders(dispatcherMessage, reqHeaders);
                    dispatcherMessage.SetExtraValue("UseCache", useCache);
                    dispatcherMessage.SetExtraValue("ExpireTime", expireTime);
                    var outputRequest = OutputRequest.Set(inputRequest);
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
                }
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
                Message message = null;

                if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await cacheService.DeleteKey("PostToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Post.GetToken");
                    return;
                }
                if(!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("PostResponseIsInvalid", 0);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PostResponseIsNull", 0);

                var useCache = dispatcherMessage.GetExtraValue<UseCache>("UseCache");

                if (response.ResCode == 0)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);

                    var expireTime = dispatcherMessage.GetExtraValue<TimeSpan?>("ExpireTime");

                    if (expireTime == null)
                    {
                        var expireInMinutes = CommonHelper.GetConfig(dispatcherMessage,"Ex-GetAddessByPostCodeVer02-RedisExpireTime").ToSafeDouble();
                        expireTime = TimeSpan.FromMinutes(expireInMinutes);
                    }

                    await SetResponseInCache(dispatcherMessage, requestManager, response, expireTime.GetValueOrDefault(), logger);
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages("Post", response.ResCode.ToString());
                    message.FaMessage = response.ResMsg;
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                if (useCache == UseCache.WithCache)
                {
                    var cachedResult = dispatcherMessage.GetExtraValue<List<JObject>>("CachedPostalCodes");
                    if (cachedResult != null && cachedResult.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        response.Data.AddRange(cachedResult);
                    }
                }

                var result = Result.Set(message, response.Data);
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>()
                {
                    { "FromCache", new string[] { "false" } },
                };
                dispatcherMessage.ContentType = "application/json";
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

        private async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response, TimeSpan expireTime, ILogger logger)
        {
            try
            {
                if (response?.Data == null || !response.Data.Any())
                    return;

                foreach (var data in response.Data)
                {
                    logger.LogInformation("DataIs: " + data.ToSafeJson());

                    var postCodeData = data.ToSafeJson().JsonDeserialize<ResponseData>();
                    if (postCodeData.Succ)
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
                                Content_Type = "application/json",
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

        private TimeSpan ConvertExpTimePatternToTimeSpan(string expireTime, ILogger logger)
        {
            try
            {
                logger.MediatorOutFlowData($"ConvertExpTimePatternToTimeSpan. expireTime is:{expireTime}");

                var items = expireTime.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                int year = 0, month = 0, week = 0, day = 0, hour = 0, minute = 0, second = 0, millisecond = 0;

                foreach (var item in items)
                {
                    if (item.EndsWith("y"))
                        year = item.Replace("y", "").ToSafeInt();
                    else if (item.EndsWith("M"))
                        month = item.Replace("M", "").ToSafeInt();
                    else if (item.EndsWith("W"))
                        week = item.Replace("W", "").ToSafeInt();
                    else if (item.EndsWith("d"))
                        day = item.Replace("d", "").ToSafeInt();
                    else if (item.EndsWith("H"))
                        hour = item.Replace("H", "").ToSafeInt();
                    else if (item.EndsWith("m"))
                        minute = item.Replace("m", "").ToSafeInt();
                    else if (item.EndsWith("ms"))
                        millisecond = item.Replace("ms", "").ToSafeInt();
                    else if (item.EndsWith("s"))
                        second = item.Replace("s", "").ToSafeInt();
                    else
                        throw new MediatorException("IncorrectExpTimePattern", 1038, new List<ErrorItemWithValue>()
                        {
                            new ErrorItemWithValue()
                            {
                                Code = 1194,
                                ParamName = "ExpireTime",
                                ParamPath = "Headers",
                                Values = new List<object>() { expireTime }
                            }
                        });
                }

                return new TimeSpan((year * 365) + (month * 30) + (week * 7) + day, hour, minute, second, millisecond);
            }
            catch (Exception ex)
            {
                logger.LogWarning("ConvertExpTimePatternToTimeSpanExc", ex);
                throw;
            }
        }

        private string GetLongPersianDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();

            string persianDate =
                pc.GetYear(date).ToString("000#") + "/" +
                pc.GetMonth(date).ToString("0#") + "/" +
                pc.GetDayOfMonth(date).ToString("0#") + " " +
                pc.GetHour(date).ToString("0#") + ":" +
                pc.GetMinute(date).ToString("0#") + ":" +
                pc.GetSecond(date).ToString("0#");

            return persianDate;
        }

        public static JObject ConvertIntoJObject(InputRequestPostCode inputRequest, Message message)
        {
            if (inputRequest == null || message == null)
                return null;

            var response = new ResponseData()
            {
                ClientRowID = inputRequest.ClientRowID,
                Postcode = inputRequest.PostCode,
                Succ = false,
                Errors = new List<ResponseError>()
                {
                     new ResponseError()
                     {
                          ErrorCode = message.RsCode,
                          ErrorMessage = message.FaMessage
                     }
                }
            };

            return JObject.FromObject(response);
        }

        #endregion
    }
}
