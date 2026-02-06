using Mediator.In.Pod.GetPublicKey.Models;
using Mediator.In.Pod.GetPublicKey.Shared;
using Microsoft.Extensions.Logging;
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

namespace Mediator.In.Pod.GetPublicKey
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var lockKey = "PodLock-";
            try
            {
                dispatcherMessage.AcceptEncoding = "gzip, deflate";

                var requestContent = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                var requestModel = string.IsNullOrEmpty(requestContent) ?
                        dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                        requestContent.JsonDeserialize<InputRequest>();

                requestModel.ValidateUserIdentityCount();
                var cachedResponseModel = new Response();

                if (requestModel.ExpireTime == null)
                {
                    TimeSpan CurrentTime = DateTime.Now.TimeOfDay;
                    var defaultExpireDate = DateTime.Now.Date.AddYears(dispatcherMessage.ApiOptions[ConstVariables.DefaultExpireTime].ToSafeInt());
                    long defaultExpireDateUnixTimestamp = defaultExpireDate.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds.ToSafeString().ToSafeLong();
                    requestModel.ExpireTime = defaultExpireDateUnixTimestamp;
                }
                    

                if (requestModel.UserIdentityList.Count == 1)
                {
                    var userIdentityItem = requestModel.UserIdentityList.FirstOrDefault();
                    var redisKey = $"PodPublicKey:{ userIdentityItem.UserIdentityType}:{ userIdentityItem.UserIdentity}";
                    dispatcherMessage.SetExtraValue("PodRedisKey", redisKey);

                    var cacheResult = await requestManager.GetCachedRequest(redisKey);
                    if (string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        lockKey += userIdentityItem.UserIdentity;
                        dispatcherMessage.SetExtraValue("PodRedisLockKey", lockKey);
                        await cacheService.GetLock(lockKey);

                        cacheResult = await requestManager.GetCachedRequest(redisKey);
                        if (!string.IsNullOrEmpty(cacheResult?.Response))
                        {
                            cachedResponseModel = cacheResult.Response.JsonDeserialize<Response>();
                            await cacheService.ReleaseLock(lockKey);
                        }
                        else
                            dispatcherMessage.SetExtraValue("SetDataInCache", true);
                    }
                    else
                        cachedResponseModel = cacheResult.Response.JsonDeserialize<Response>();
                }

                if (cachedResponseModel?.Results == null)
                {

                    AddHeaders(dispatcherMessage);
                    CreatePodRequest(dispatcherMessage, requestModel);
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    logger.MediatorInFlowData($@"PodPublicKey GetKeyServiceCall");
                }
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodes.SuccessResult);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, logger, cachedResponseModel);
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                    dispatcherMessage.ContentType = "application/json";
                    logger.MediatorInFlowData($@"PodPublicKey GetKeyDromCache");
                }

                logger.MediatorInFlowData($@"PodPublicKey RequestCreatePublicKey");
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock(lockKey);
                throw;
            }
            catch (Exception exception)
            {
                await cacheService.ReleaseLock(lockKey);
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", (int)RsCodes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response.ErrorCount != 0)
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodes.UnknownError);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, logger, response);
                        logger.MediatorOutFlowData($@"PodPublicKey GetFailedPublicKeyService");
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodes.SuccessResult);
                        var cacheEnable = dispatcherMessage.GetExtraValue<bool>("SetDataInCache");
                        if (cacheEnable)
                        {
                            var expireDate = response.Results.FirstOrDefault().ExpireTime.GetValueOrDefault(0) - ((long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds);
                            await requestManager.SetRequestCache(new EsbCacheItemModel
                            {
                                CacheKey = dispatcherMessage.GetExtraValue<string>("PodRedisKey"),
                                ExpireTime = TimeSpan.FromMilliseconds(expireDate),
                                RequestId=dispatcherMessage.RequestId,
                                EsbCacheItem = new EsbCacheItem
                                {
                                    Response = dispatcherMessage.EndPointResponse,
                                    CacheDateTime = DateTime.Now,
                                    Content_Type = "application/json",
                                    StatusCode = System.Net.HttpStatusCode.OK
                                }
                            },
                            dispatcherMessage);
                        }
                        logger.MediatorOutFlowData($@"PodPublicKey GetSuccessPublicKeyServiceActiveCache:{cacheEnable}");
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, logger, response);
                    }
                }
                else
                {
                    Message message;
                    if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        message = await requestManager.GetResultMessageByRsCode(815);
                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                        logger.MediatorOutFlowData("PodTokenInEsbConfigIsUnauthorized");
                    }
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodes.ServiceUnavailable);

                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, logger);
                    logger.MediatorOutFlowData($@"PodPublicKey GetUnSuccessPublicKeyService");
                }

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", (int)RsCodes.UnknownError);
            }
            finally
            {
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("PodRedisLockKey"));
            }
        }

        private void AddHeaders(DispatcherMessage dispatcherMessage)
        {
            var authorization = $"Bearer {dispatcherMessage.ApiOptions["PodToken"]}";

            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authorization });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { authorization };
        }

        private void CreatePodRequest(DispatcherMessage dispatcherMessage, InputRequest requestModel)
        {
            var clientId = dispatcherMessage.ApiOptions["PodClientId"];
            dispatcherMessage.EndPointModel.EndPointUri = string.Format(dispatcherMessage.EndPointModel.EndPointUri, clientId);
            var (algorithm, keySize, keyFormat) = GetPodOptions(dispatcherMessage);

            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("algorithm", algorithm),
                new KeyValuePair<string, string>("keySize", keySize),
                new KeyValuePair<string, string>("keyFormat", keyFormat),
            };

            foreach (var item in requestModel.UserIdentityList)
            {
                var userIdentityType = item.UserIdentityType.ToLower();
                if (userIdentityType == "phonenumber")
                    userIdentityType = "phone_number";
                dispatcherMessage.UrlEncodeParams.Add(new KeyValuePair<string, string>("userIdentityType", userIdentityType));
                dispatcherMessage.UrlEncodeParams.Add(new KeyValuePair<string, string>("userIdentity", item.UserIdentity));
            }
            dispatcherMessage.UrlEncodeParams.Add(new KeyValuePair<string, string>("expireTime", requestModel.ExpireTime.ToSafeString()));

        }

        private (string algorithm, string keySize, string keyFormat) GetPodOptions(DispatcherMessage dispatcherMessage)
        {
            var algorithm = string.Empty;
            var keySize = string.Empty;
            var keyFormat = string.Empty;

            var podPublicKeyOptions = dispatcherMessage.ApiOptions["PodPublicKeyOptions"].Split(',');
            foreach (var option in podPublicKeyOptions)
            {
                var item = option.Split(':');

                if (item[0] == PodKeyOptions.algorithm.ToString())
                    algorithm = item[1];
                if (item[0] == PodKeyOptions.keySize.ToString())
                    keySize = item[1];
                if (item[0] == PodKeyOptions.keyFormat.ToString())
                    keyFormat = item[1];
            }
            return (algorithm, keySize, keyFormat);
        }
    }
}
