using Mediator.Ex.Nix.Transport.TokenV3.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Nix.Transport.TokenV3.Helpers;
using Mediator.Ex.Nix.Transport.TokenV3.Models;
using Mediator.Ex.Nix.Transport.TokenV3.Shared;
using Microsoft.Extensions.Logging;
using System.Net;

//ESBEX-3285
namespace Mediator.Ex.Nix.Transport.TokenV3
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = false;
            var redisKeyName = MediatorConst.TokenV3KeyName;

            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.NixTransportToken);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("NixTransportTokenIsNull", (int)RsCodeType.UnknownError);

                useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                if (useCache)
                {
                    if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.ExtraRedisKey, out var extraKey) && string.IsNullOrWhiteSpace(extraKey))
                        redisKeyName += extraKey;

                    var redisData = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrWhiteSpace(redisData))
                    {
                        await cacheService.GetLock(redisKeyName);
                        redisData = await cacheService.GetKey<string>(redisKeyName);
                        if (string.IsNullOrWhiteSpace(redisData))
                        {
                            SendRequest(dispatcherMessage);
                            CalculateHeaders(dispatcherMessage, token);
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            SetResultFromCache(dispatcherMessage, message, redisData);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        SetResultFromCache(dispatcherMessage, message, redisData);
                    }
                }
                else
                {
                    SendRequest(dispatcherMessage);
                    CalculateHeaders(dispatcherMessage, token);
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
            var useCache = false;
            try
            {
                if (dispatcherMessage.StatusCode != HttpStatusCode.OK)
                    throw new MediatorException("NixTransportTokenV3StatusNotOk", (int)RsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("NixTransportTokenV3ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("NixTransportTokenV3ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;
                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        if (string.IsNullOrWhiteSpace(response.Result.Data?.AccessToken))
                            throw new MediatorException("NixTransportTokenV3DataResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        result = Result.Create(message, response);

                        dispatcherMessage.SetExtraValue(MediatorConst.TokenV3KeyName, $"{MediatorConst.Bearer} {response.Result.Data.AccessToken}");

                        useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                        if (useCache)
                        {
                            TimeSpan? expireTimeSpan = null;
                            var expireTime = response.Result.Data.ExpiresIn != null ? response.Result.Data.ExpiresIn.ToSafeInt() : CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeInt();
                            if (expireTime > 0)
                                expireTimeSpan = TimeSpan.FromSeconds(expireTime);

                            var redisKeyName = MediatorConst.TokenV3KeyName;
                            if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.ExtraRedisKey, out var extraKey) && string.IsNullOrWhiteSpace(extraKey))
                                redisKeyName += extraKey;

                            await cacheService.SetAsync(redisKeyName, result.ResultData.ToSafeJson(), expireTimeSpan);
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
                    logger.MediatorOutFlowCatch($"ResponseStatusUnsuccess-StatusCode:{response.Status?.StatusCode} Message:{response.Status?.Message}");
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
                    await cacheService.ReleaseLock(MediatorConst.TokenV3KeyName);
            }
        }

        #region Private Mehtod

        public static void SetResultFromCache(DispatcherMessage dispatcherMessage, Message message, string redisData)
        {
            var redisDataDeserialized = redisData.JsonDeserialize<RedisData>();
            var result = Result.Create(message, redisDataDeserialized);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.TokenV3KeyName, $"{MediatorConst.Bearer} {result?.ResultData?.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
            var clientId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ClientId);
            var clientSecret = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ClientSecret);

            var outputRequest = OutputRequest.Create(username, password, clientId, clientSecret);

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token)
        {
            var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PidValue);
            var headers = new Dictionary<string, string>()
    {
                { MediatorConst.PidKey , pid },
                { MediatorConst.Authorization, token},
                { MediatorConst.ContentType, MediatorConst.JsonContentType},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        #endregion
    }
}
