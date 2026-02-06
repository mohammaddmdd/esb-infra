using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Post.AccuratePosition.Models;
using Mediator.Post.AccuratePosition.Shared;
using Mediator.Post.AccuratePosition.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Post.AccuratePosition.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Post.AccuratePosition
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                TimeSpan? expireTime = null;
                if (dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.ExpireTime))
                    expireTime = CommonHelper.ConvertExpTimePatternToTimeSpan(dispatcherMessage.RequestHeaders[MediatorConst.ExpireTime].FirstOrDefault(), logger);

                var useCache = UseCache.WithCache;
                var isUseCache = dispatcherMessage.ApiOptions[MediatorConst.IsUseCache].ToSafeBool();
                if (isUseCache && dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.UseCache))
                {
                    var headerUseCache = dispatcherMessage.RequestHeaders[MediatorConst.UseCache].FirstOrDefault();
                    var isValidHeaderUseCache = Enum.TryParse(headerUseCache, true, out useCache) && Enum.IsDefined(typeof(UseCache), useCache);

                    if (!isValidHeaderUseCache)
                    {
                        throw new MediatorException("HeaderUseCacheIsInvalid", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>
                        {
                            new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue , ParamName = MediatorConst.UseCache , ParamPath=MediatorConst.UseCache ,Values =new List<object>{ headerUseCache } }
                        });
                    }
                }

                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();
                var postalCodes = body.JsonDeserialize<InputRequest>().PostCodes;

                inputRequest.Validate();

                var totalCount = postalCodes.Count();
                var cachedCount = 0;

                #region UseCache
                
                if (isUseCache && (useCache == UseCache.WithCache || useCache == UseCache.OnlyCache))
                {
                    var (cacheList, cacheDateTime) = await CheckExsitsCachedPostalCodes(requestManager, inputRequest.PostCodes, postalCodes);

                    cachedCount = cacheList.Count;

                    if (useCache == UseCache.OnlyCache || cachedCount == postalCodes.Count)
                    {
                        logger.MediatorInFlowData($"InputPostalCodesCount:{totalCount} Client:{dispatcherMessage.ClientId}");
                        logger.MediatorInFlowData($"CachedPostalCodesCount:{cachedCount} Client:{dispatcherMessage.ClientId}");

                        dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                        if (cacheList.Any())
                            dispatcherMessage.ResponseHeaders.Add(MediatorConst.CacheDateTime, new string[] { CommonHelper.GetLongPersianDate(cacheDateTime) });

                        if (useCache == UseCache.OnlyCache)
                        {
                            var postRscode = (int)PostRsCodeType.PostcodeNotExists;
                            var postMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, postRscode.ToString());
                            postMessage.RsCode = postRscode;
                            var nonCachedPostCodes = inputRequest.PostCodes.Select(p => Data.CreateResult(p, postMessage)).ToList();
                            cacheList.AddRange(nonCachedPostCodes);

                            if (nonCachedPostCodes.Count == postalCodes.Count)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                        }

                        var result = Result.Set(message, cacheList);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();

                        dispatcherMessage.ResponseHeaders.Add(MediatorConst.FromCache, new string[] { MediatorConst.True });
                        dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                        return;
                    }
                    dispatcherMessage.SetExtraValue(MediatorConst.CachedPostalCodes, cacheList);
                }

                #endregion

                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.PostServiceToken);
                CalculateHeaders(dispatcherMessage, token);

                if (string.IsNullOrEmpty(inputRequest.Signature) && dispatcherMessage.ApiOptions[MediatorConst.IsUseSign].ToSafeBool())
                {
                    var signedData = SignData(dispatcherMessage, inputRequest, logger);
                    inputRequest.Signature = signedData;
                }

                logger.MediatorInFlowData($"InputPostalCodesCount:{totalCount} Client:{dispatcherMessage.ClientId}");
                logger.MediatorInFlowData($"CachedPostalCodesCount:{cachedCount} Client:{dispatcherMessage.ClientId}");

                dispatcherMessage.SetExtraValue(MediatorConst.UseCache, useCache);
                dispatcherMessage.SetExtraValue(MediatorConst.ExpireTime, expireTime);

                var outputRequest = OutputRequest.Set(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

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
                    cacheService.DeleteKey(MediatorConst.PostToken);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(MediatorConst.GetToken);
                    return;
                }

                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("PostResponseIsNull", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PostResponseIsNull", (int)RsCodeType.UnknownError);

                var useCache = dispatcherMessage.GetExtraValue<UseCache>(MediatorConst.UseCache);
                var isUseCache = dispatcherMessage.ApiOptions[MediatorConst.IsUseCache].ToSafeBool();

                var message = response.ResCode == (int)PostRsCodeType.PostSuccessResult ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToString(), (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);

                if (message.RsCode == (int)RsCodeType.SuccessResult)
                {
                    var expireTime = dispatcherMessage.GetExtraValue<TimeSpan?>(MediatorConst.ExpireTime);
                    if (expireTime == null)
                    {
                        var expireTimeInMinute = dispatcherMessage.ApiOptions[MediatorConst.RedisExpireTime].ToSafeDouble();
                        expireTime = TimeSpan.FromMinutes(expireTimeInMinute);
                    }

                    await SetResponseInCache(dispatcherMessage, requestManager, logger, response, expireTime.GetValueOrDefault());
                }
                else
                {
                    if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrEmpty(response.ResMsg))
                        message.FaMessage = response.ResMsg;
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }


                if (isUseCache && useCache == UseCache.WithCache)
                {
                    var cacheResult = dispatcherMessage.GetExtraValue<List<Data>>(MediatorConst.CachedPostalCodes);
                    if (cacheResult != null && cacheResult.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        response.Data.AddRange(cacheResult);
                    }
                }

                var result = Result.Set(message, response.Data);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>()
                {
                    { MediatorConst.FromCache , new string [] { MediatorConst.False } }
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token)
        {
            Dictionary<string, string> headerDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.Authorization, token }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerDictionary);
        }        

        private async Task<(List<Data> CacheList, DateTime CacheDateTime)> CheckExsitsCachedPostalCodes(IRequestManager requestManager, List<InputPostCode> inputPostCodes, List<InputPostCode> postCodes)
        {
            var cachePostalCodes = new List<Data>();
            var cacheDateTimeList = new List<DateTime>();
            foreach (var item in postCodes)
            {
                var redisKey = $"Post:{MediatorConst.AccuratePosition}:{item.PostCode}";
                var cacheResponse = await requestManager.GetCachedRequest(redisKey);
                if (!string.IsNullOrWhiteSpace(cacheResponse?.Response))
                {
                    cachePostalCodes.Add(cacheResponse.Response.JsonDeserialize<Data>());
                    cacheDateTimeList.Add(cacheResponse.CacheDateTime);
                    inputPostCodes.RemoveAll(a => a.PostCode == item.PostCode);
                }
            }

            return (cachePostalCodes, cacheDateTimeList.Any() ? cacheDateTimeList.Min() : DateTime.MinValue);
        }
                
        private async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ILogger logger, Response response, TimeSpan expireTime)
        {
            try
            {
                if (response?.Data == null || !response.Data.Any())
                    return;

                foreach (var item in response.Data)
                {
                    logger.LogInformation($"DataIs: {item.ToSafeJson()}");
                    if (item.Succ.GetValueOrDefault())
                    {
                        var cacheObj = new EsbCacheItemModel()
                        {
                            CacheKey = $"Post:{MediatorConst.AccuratePosition}:{item.Postcode}",
                            ExpireTime = expireTime,
                            RequestId = dispatcherMessage.RequestId,
                            EsbCacheItem = new EsbCacheItem
                            {
                                CacheDateTime = DateTime.Now,
                                Content_Type = MediatorConst.JsonContentType,
                                Response = item.ToSafeJson(),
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

        private string SignData(DispatcherMessage dispatcherMessage, InputRequest inputRequest, ILogger logger)
        {
            try
            {
                var dataToSign = $"{dispatcherMessage.ApiOptions[MediatorConst.Username]},{dispatcherMessage.ApiOptions[MediatorConst.ServiceID]},{inputRequest.ClientBatchID},{inputRequest.PostCodes.Count}";
                var privateKey = dispatcherMessage.ApiOptions[MediatorConst.PrivateKey];
                var signedData = SignHelper.SignData(dataToSign.ConvertToBytes(), privateKey, logger);
                if (signedData == null)
                    throw new MediatorException("InvalidSignedData", (int)RsCodeType.WrongInputParameters);

                return Convert.ToBase64String(signedData);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInSignData", (int)RsCodeType.UnknownError);
            }
        }

        #endregion
    }
}
