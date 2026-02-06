using Mediator.Ex.PodIpg.HandShake.Models;
using Mediator.Ex.PodIpg.HandShake.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.PodIpg.HandShake.Helpers.HeaderHelper;

namespace Mediator.Ex.PodIpg.HandShake
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string lockKey = string.Empty;
            bool redisEnabled = false;

            try
            {
                redisEnabled = IsRedisEnabled(dispatcherMessage);

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    impureInputRequest.JsonDeserialize<InputRequest>();

                dispatcherMessage.ApiOptions.TryGetValue(Settings.PodTokenModule, out string podTokenModule);

                if (string.IsNullOrWhiteSpace(inputRequest.ClientId))
                    inputRequest.ClientId = dispatcherMessage.ApiOptions[GetClientConfig(podTokenModule)];

                if (redisEnabled)
                {
                    Result result = await SetCachedResultModel(cacheService, requestManager, inputRequest.ClientId);
                    if (result != null)
                    {
                        SetExtraDataAndEndPointResponse(dispatcherMessage, result);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        lockKey = $"{ConstVariables.CachKeyHeader}Lock:{inputRequest.ClientId}";
                        dispatcherMessage.SetExtraValue(ConstVariables.PodRedisHandShakeLockKey, lockKey);
                        await cacheService.GetLock(lockKey);
                        result = await SetCachedResultModel(cacheService, requestManager, inputRequest.ClientId);

                        if (result != null)
                        {
                            await cacheService.ReleaseLock(lockKey);
                            SetExtraDataAndEndPointResponse(dispatcherMessage, result);
                            dispatcherMessage.IsPreMediationStep = true;
                        }
                    }
                }
                
                if (string.IsNullOrWhiteSpace(inputRequest.DeviceClientIp))
                    inputRequest.DeviceClientIp = dispatcherMessage.ApiOptions[Settings.DeviceClientIp].ToSafeString();
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
                var token = dispatcherMessage.ApiOptions[GetTokenConfig(podTokenModule)];
                dispatcherMessage.EndPointModel.EndPointUri = $"{dispatcherMessage.GetEndPoint()}/{inputRequest.ClientId}";
                HeaderHelper.AddOrUpdate(dispatcherMessage, "Authorization", $"Bearer {token}");
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException ex)
            {
                if (redisEnabled)
                    await cacheService.ReleaseLock(lockKey);
                throw;
            }
            catch (Exception ex)
            {
                if (redisEnabled)
                    await cacheService.ReleaseLock(lockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            bool redisEnabled = false;
            try
            {
                redisEnabled = IsRedisEnabled(dispatcherMessage);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodIpgResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessages("PodIpg", response.Error);

                dispatcherMessage.StaticValues.TryGetValue(Settings.DuplicateCode, out string duplicateCode);
                if (!string.IsNullOrWhiteSpace(duplicateCode))
                {
                    var duplicateCodes = duplicateCode.ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (duplicateCodes.Contains(response.Error.ToSafeString()))
                        message.FaMessage = response.ErrorDescription;
                }

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                Result result = Result.Create(message, response);

                if (redisEnabled)
                {
                    if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                        dispatcherMessage.FlowState = false;
                    else if (dispatcherMessage.EndPointResponse.Length < dispatcherMessage.ApiOptions[Settings.CacheLimitSize].ToSafeLong())
                        await SetCacheData(dispatcherMessage, response, cacheService);
                }
                SetExtraDataAndEndPointResponse(dispatcherMessage, result);
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
            finally
            {
                if (redisEnabled)
                    await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>(ConstVariables.PodRedisHandShakeLockKey));
            }
        }

        #region PRIVATE METHODS

        private bool IsRedisEnabled(DispatcherMessage dispatcherMessage)
        {
            return dispatcherMessage.StaticValues.ContainsKey(Settings.HandShakeHasRedis) && dispatcherMessage.StaticValues[Settings.HandShakeHasRedis].ToSafeBool();
        }

        private async Task<Result> SetCachedResultModel(IBackendCacheService cacheService, IRequestManager requestManager, string clientId)
        {
            Result result = null;
            var cacheResult = await cacheService.GetKey<string>($"{ConstVariables.CachKeyHeader}:{clientId}");
            if (!string.IsNullOrEmpty(cacheResult))
            {
                var response = cacheResult.JsonDeserialize<Response>();
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                result = Result.Create(message, response);
            }
            return result;
        }

        private void SetExtraDataAndEndPointResponse(DispatcherMessage dispatcherMessage, Result result)
        {
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = ConstVariables.ContetTypeApplicationJson;
            dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
        }

        private async Task SetCacheData(DispatcherMessage dispatcherMessage, Response response, IBackendCacheService cacheService)
        {
            var expireTime = TimeSpan.FromSeconds(response.ExpiresIn.GetValueOrDefault(0) - dispatcherMessage.ApiOptions[Settings.DifferenceOnExpiresInWithPod].ToSafeLong());//in seconds
            await cacheService.SetKey($"{ConstVariables.CachKeyHeader}:{response.Client.ClientId}", response.ToSafeJson(), expireTime);
        }

        private string GetClientConfig(string podTokenModule)
        {
            Enum.TryParse(typeof(PodTokenModule), podTokenModule, true, out object module);

            string clientKey = string.Empty;
            switch (module)
            {
                case PodTokenModule.PodIpg:
                    clientKey = Settings.IpgClientId;
                    break;

                case PodTokenModule.PodDgt:
                    clientKey = Settings.DgtClientId;
                    break;

                default:
                    clientKey = Settings.IpgClientId;
                    break;
            }
            return clientKey;
        }

        private string GetTokenConfig(string podTokenModule)
        {
            Enum.TryParse(typeof(PodTokenModule), podTokenModule, true, out object module);
            string tokenKey = string.Empty;
            switch (module)
            {
                case PodTokenModule.PodIpg:
                    tokenKey = Settings.IpgToken;
                    break;

                case PodTokenModule.PodDgt:
                    tokenKey = Settings.DgtToken;
                    break;

                default:
                    tokenKey = Settings.IpgToken;
                    break;
            }
            return tokenKey;
        }
        #endregion
    }
}