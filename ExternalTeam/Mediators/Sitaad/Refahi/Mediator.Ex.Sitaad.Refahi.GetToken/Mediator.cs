using Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Sitaad.Refahi.GetToken.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Sitaad.Refahi.GetToken.Models;
using Mediator.Ex.Sitaad.Refahi.GetToken.Shared;
using Microsoft.Extensions.Logging;

//ESBEX-3515
namespace Mediator.Ex.Sitaad.Refahi.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = MediatorConst.SitaadRefahiToken;
            var useCache = false;

            try
            {
                if (dispatcherMessage.MultipartContents != null)
                    dispatcherMessage.SetExtraValue(MediatorConst.MultipartContent, dispatcherMessage.MultipartContents);

                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.RedisKeyName, out var extraKey) && !string.IsNullOrWhiteSpace(extraKey))
                    redisKeyName += extraKey;
                dispatcherMessage.SetExtraValue(MediatorConst.RedisKey, redisKeyName);

                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                    useCache = hasUseCache.ToSafeBool();

                if (useCache)
                {
                    var token = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        await cacheService.GetLock(redisKeyName);
                        token = await cacheService.GetKey<string>(redisKeyName);
                        if (string.IsNullOrWhiteSpace(token))
                        {
                            CalculateHeader(dispatcherMessage);
                            SendRequest(dispatcherMessage);
                        }
                        else
                        {
                            SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                        SetResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                }
                else
                {
                    CalculateHeader(dispatcherMessage);
                    SendRequest(dispatcherMessage);
                }
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisKeyName = string.Empty;
            bool useCache = false;

            try
            {
                redisKeyName = dispatcherMessage.GetExtraValue<string>(MediatorConst.RedisKey);
                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var hasUseCache))
                    useCache = hasUseCache.ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadRefahiTokenResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                Result result;
                Message message;
                var innerStatus = response.Result?.Status;

                if (innerStatus != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    if (successCodes.Contains(innerStatus.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null || string.IsNullOrWhiteSpace(data.Token))
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else
                        {
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response: data);

                            dispatcherMessage.SetExtraValue(MediatorConst.SitaadRefahiToken, $"{MediatorConst.Bearer} {data.Token}");

                            if (useCache)
                            {
                                TimeSpan? expireTimeSpan = null;
                                double expireTime = 0;

                                if (!string.IsNullOrWhiteSpace(data.ExpiresAt))
                                {
                                    var expiresAt = DateTime.ParseExact(data.ExpiresAt, "dd/MM/yyyy, HH:mm", null);
                                    var difference = expiresAt - DateTime.Now;
                                    expireTime = difference.TotalSeconds;
                                }
                                else
                                    expireTime = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeInt();

                                if (expireTime > 0)
                                    expireTimeSpan = TimeSpan.FromSeconds(expireTime);

                                var redisData = RedisData.Set(data);
                                await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), expireTimeSpan);
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, innerStatus.StatusCode?.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(innerStatus.Message))
                            message.FaMessage = innerStatus.Message;

                        result = Result.Create(message);
                    }
                }
                else
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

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
                    await cacheService.ReleaseLock(redisKeyName);
            }
        }

        #region PrivateMethod

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
            var packageId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);

            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.ApiKey, apiKey},
                { MediatorConst.PackageId, packageId},
                { MediatorConst.ContentType ,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);

            var outputRequest = OutputRequest.Create(username, password);

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Create(message, cacheData).ToSafeJson();

            dispatcherMessage.SetExtraValue(MediatorConst.SitaadRefahiToken, $"{MediatorConst.Bearer} {cacheData.Token}");

            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.IsPreMediationStep = true;
        }

        #endregion
    }
}
