using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Bpi.Insurance.Token.Models;
using Mediator.Ex.Bpi.Insurance.Token.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Bpi.Insurance.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2447
namespace Mediator.Ex.Bpi.Insurance.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var redisKeyName = "BpiInsuranceToken";
            var useCache = false;

            try
            {
                if (dispatcherMessage.StaticValues.TryGetValue("Ex-Insurance-RedisKeyName", out var extraKey))
                    redisKeyName += extraKey;
                dispatcherMessage.SetExtraValue("RedisKey", redisKeyName);

                if (dispatcherMessage.ApiOptions.TryGetValue("Ex-Insurance-UseCache", out var hasUseCache))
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
                            SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                }
                else
                {
                    CalculateHeader(dispatcherMessage);
                    SendRequest(dispatcherMessage);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisKeyName = string.Empty;
            bool useCache = false;

            try
            {
                redisKeyName = dispatcherMessage.GetExtraValue<string>("RedisKey");

                if (dispatcherMessage.ApiOptions.TryGetValue("Ex-Insurance-UseCache", out var hasUseCache))
                    useCache = hasUseCache.ToSafeBool();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("InsuranceTokenResponseIsEmpty", 4129);

                if (dispatcherMessage.StatusCode != HttpStatusCode.OK)
                    throw new MediatorException("InsuranceTokenResponseIsNotOk", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (string.IsNullOrWhiteSpace(response.AccessToken))
                    throw new MediatorException("InsuranceTokenResponseIsNull", 4129);

                if (useCache)
                {
                    if (response.ExpiresIn is null || response.ExpiresIn == 0)
                        throw new MediatorException("InsuranceExpireInSecondsIsNull", 4129);

                    var tokenExpiresIn = TimeSpan.FromSeconds(response.ExpiresIn.GetValueOrDefault(0));
                    var redisData = RedisData.Set(response);
                    await cacheService.SetAsync(redisKeyName, redisData.ToSafeJson(), tokenExpiresIn);
                }

                dispatcherMessage.SetExtraValue("BpiInsuranceToken", $"Bearer {response.AccessToken}");
                var message = await requestManager.GetResultMessageByRsCode(1);
                var result = Result.Set(message, response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
            finally
            {
                if (useCache)
                    await cacheService.ReleaseLock(redisKeyName);
            }
        }

        #region PrivateMethod

        private void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["Ex-Insurance-UserName"]}:{dispatcherMessage.ApiOptions["Ex-Insurance-Password"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            var headersKeyValues = new Dictionary<string, string>
            {
                { "Authorization", authBasic},
                { "Content-type" ,"application/x-www-form-urlencoded"}
            };
            HeaderHelpers.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private void SendRequest(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Create(
                dispatcherMessage.ApiOptions["Ex-Insurance-GrantType"],
                dispatcherMessage.ApiOptions["Ex-Insurance-Scope"]);

            dispatcherMessage.UrlEncodeParams = outputRequest;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }

        private void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var cacheData = response.JsonDeserialize<RedisData>();
            var result = Result.Set(message, cacheData);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue("BpiInsuranceToken", $"Bearer {cacheData.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = "application/json";
        }

        #endregion
    }
}