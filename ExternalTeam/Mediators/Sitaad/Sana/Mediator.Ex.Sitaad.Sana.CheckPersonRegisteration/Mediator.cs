using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels;
using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Helpers;
using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Shared;
using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models;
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
using StackExchange.Redis;
using System.Linq;
using System.Net;
using System;

//ESBEX-2857
//ESBEX-3363
namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (useCache)
                {
                    // dispatcherMessage.SetExtraValue(MediatorConst.SanaInputRequest, inputRequest.ToSafeJson());

                    var redisKey = $"SitaadSana-NationalCode:{inputRequest?.NationalityCode}";
                    var cacheResult = await requestManager.GetCachedRequest(redisKey);
                    if (string.IsNullOrWhiteSpace(cacheResult?.Response))
                    {
                        await cacheService.GetLock(MediatorConst.SanaRedisKeyLock);
                        cacheResult = await requestManager.GetCachedRequest(redisKey);
                        if (string.IsNullOrWhiteSpace(cacheResult?.Response))
                        {
                            SendRequest(dispatcherMessage, inputRequest);
                            CalculateHeader(dispatcherMessage);
                        }
                        else
                        {
                            SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), cacheResult);
                            await cacheService.ReleaseLock(MediatorConst.SanaRedisKeyLock);
                        }
                    }
                    else
                    {
                        SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), cacheResult);
                    }
                }
                else
                {
                    SendRequest(dispatcherMessage, inputRequest);
                    CalculateHeader(dispatcherMessage);
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.SanaRedisKeyLock);

                throw;
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.SanaRedisKeyLock);

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();

            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SanaResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SanaResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                Message message;
                Result result;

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
                            if (data.ResultValue is null)
                                throw new MediatorException("SanaResponseResultValueIsNull", (int)RsCodeType.InvalidServerResponse);

                            if (data.ResultValue.GetValueOrDefault())
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                                if (useCache)
                                {
                                    var expireInMinutes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.RedisExpireTime).ToSafeDouble();
                                    var expireTime = TimeSpan.FromMinutes(expireInMinutes);

                                    //var inputRequest = dispatcherMessage.GetExtraValue<string>(MediatorConst.SanaInputRequest)?.JsonDeserialize<InputRequest>();
                                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                                    await SetResponseInCache(dispatcherMessage, requestManager, response, expireTime, inputRequest, logger);
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(data.ErrorCode))
                                {
                                    message = IsDigit(data.ErrorCode) 
                                        ? await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ErrorCode) 
                                        : await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                }
                                else
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoPersonFound);
                            }

                            result = Result.Create(message, data);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode?.ToSafeString());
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
            finally
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.SanaRedisKeyLock);
            }
        }

        #region Private Methods

        public static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SitaadSanaApiKey);
            var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SitaadSanaPackageId);
            var tokenValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenValue);

            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey, apiKeyValue },
                { MediatorConst.PackageId, packageIdValue },
                { MediatorConst.Token , tokenValue },
                { MediatorConst.ContentType,MediatorConst.JsonContentType },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }

        private static async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response, TimeSpan expireTime, InputRequest inputRequest, ILogger logger)
        {
            try
            {
                if (response?.Result?.Data == null || string.IsNullOrWhiteSpace(inputRequest.NationalityCode))
                    return;

                var data = response.Result.Data;

                logger.MediatorOutFlowData("ResponseResultData:" + data.ToSafeJson());

                var cacheObj = new EsbCacheItemModel
                {
                    CacheKey = $"SitaadSana-NationalCode:{inputRequest.NationalityCode}",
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
            catch (Exception ex)
            {
                logger.LogWarning("SetToCacheExc", ex);
            }
        }

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, EsbCacheItem cacheResult)
        {
            var data = cacheResult?.Response;
            if (!string.IsNullOrWhiteSpace(data))
            {
                var result = Result.Create(message, data.JsonDeserialize<Data>());
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var outputRequest = OutputRequest.Create(inputRequest);

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }
        #endregion
    }
}