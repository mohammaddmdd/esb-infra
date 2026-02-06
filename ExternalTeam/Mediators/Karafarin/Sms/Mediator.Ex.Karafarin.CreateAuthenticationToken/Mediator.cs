using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Karafarin.CreateAuthenticationToken.Models;
using Mediator.Ex.Karafarin.CreateAuthenticationToken.Shares;
using Mediator.Ex.Karafarin.CreateAuthenticationToken.Models.SubModels;

//ESBEX-2645
namespace Mediator.Ex.Karafarin.CreateAuthenticationToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = "KarafarinSMSToken";
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue(MediatorConst.RedisKeyName, out var extraKey))
                    redisKeyName += extraKey;

                dispatcherMessage.SetExtraValue(MediatorConst.RedisKey, redisKeyName);

                useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache].ToSafeBool();

                if (useCache)
                {
                    var token = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        await cacheService.GetLock(redisKeyName);
                        token = await cacheService.GetKey<string>(redisKeyName);

                        if (string.IsNullOrWhiteSpace(token))
                            SendRequest(dispatcherMessage);
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            SetResultFromCach(dispatcherMessage, message, token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        SetResultFromCach(dispatcherMessage, message, token);
                    }
                }
                else
                    SendRequest(dispatcherMessage);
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
            var useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache].ToSafeBool();

            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("KarafarinStatusCodeIsUnsuccess", (int)RsCodeType.UnknownError);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("KarafarinTokenResponseEmpty", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response is null || string.IsNullOrWhiteSpace(response.JwtToken))
                    throw new MediatorException("KarafarinTokenResponseNull", (int)RsCodeType.UnknownError);

                redisKeyName = dispatcherMessage.GetExtraValue<string>(MediatorConst.RedisKey);

                if (useCache)
                {
                    if (response.Expiration.GetValueOrDefault(0) == 0)
                        throw new MediatorException("KarafarinExpirationNull", (int)RsCodeType.UnknownError);

                    var expireTimeConfig = dispatcherMessage.ApiOptions[MediatorConst.TokenExpirationMins];
                    var tokenExpiresIn = !string.IsNullOrWhiteSpace(expireTimeConfig) ? TimeSpan.FromMinutes(expireTimeConfig.ToSafeLong()) : TimeSpan.FromMilliseconds(response.Expiration.Value);

                    var redisData = RedisData.Create(response);
                    await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), tokenExpiresIn);
                }

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response).ToSafeJson();
                dispatcherMessage.SetExtraValue(MediatorConst.KarafarinToken, $"{MediatorConst.Bearer} {response.JwtToken}");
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

        #region Private Methods

        private static void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var redisData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Set(message, redisData).ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.KarafarinToken, $"{MediatorConst.Bearer} {redisData.JwtToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Create(
                dispatcherMessage.ApiOptions[MediatorConst.UserName],
                dispatcherMessage.ApiOptions[MediatorConst.Password]
                );

            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
        }

        #endregion
    }
}