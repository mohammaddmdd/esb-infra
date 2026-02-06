using Mediator.Dgt.Pod.Sso.GetListKeys.Shared;
using Mediator.Dgt.Pod.SSO.GetListKeys.Helpers;
using Mediator.Dgt.Pod.SSO.GetListKeys.Models;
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

namespace Mediator.Dgt.Pod.SSO.GetListKeys;

/// <summary>
/// دریافت لیست کلیدها
/// ESBDGT-738
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {

        string lockKey = string.Empty;
        bool redisEnabled = false;

        try
        {
            redisEnabled = IsRedisEnabled(dispatcherMessage);

            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();


            if (redisEnabled)
            {
                Result result = await SetCachedResultModel(cacheService, requestManager, inputRequest.KeyId, logger);

                if (result != null)
                {
                    SetEndPointResponse(dispatcherMessage, result);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    lockKey = $"{ConstVariables.CachKeyHeader}Lock:{inputRequest.KeyId}";
                    dispatcherMessage.SetExtraValue(ConstVariables.PodRedisGetListKeysLockKey, lockKey);
                    await cacheService.GetLock(lockKey);
                    result = await SetCachedResultModel(cacheService, requestManager, inputRequest.KeyId, logger);

                    if (result != null)
                    {
                        await cacheService.ReleaseLock(lockKey);
                        SetEndPointResponse(dispatcherMessage, result);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
            }

            var headers = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization, $"Bearer {dispatcherMessage.ApiOptions[Settings.Token]}"}

                };
            if (!string.IsNullOrEmpty(inputRequest.EncryptKeyId))
                headers.Add(ConstVariables.XEncryptKeyId, inputRequest.EncryptKeyId);

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
            dispatcherMessage.EndPointModel.EndPointUri += $"/{inputRequest.KeyId}";
            dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

        }
        catch (MediatorException)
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
                throw new MediatorException("GetListKeysResponseIsNull", (int)RsCodeTypes.UnknownError);

            Message message = new Message();
            if (dispatcherMessage.IsSuccessStatusCode)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
            }
            else
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                message.FaMessage = response.ErrorDescription.ToSafeString();

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.ErrorDescription))
                message.FaMessage = response.ErrorDescription;


            response.ReferenceNumber = dispatcherMessage.ResponseHeaders.GetValue(ConstVariables.XReferenceNumber).FirstOrDefault();
            Result result = Result.Create(message, response, logger);

            if (redisEnabled && response?.ExpireTime.GetValueOrDefault(-1) != -1)
            {
                await SetCacheData(dispatcherMessage, response, cacheService);
            }
            SetEndPointResponse(dispatcherMessage, result);
        }
        catch (MediatorException)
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
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>(ConstVariables.PodRedisGetListKeysLockKey));
        }
    }

    #region PRIVATE METHODS

    private bool IsRedisEnabled(DispatcherMessage dispatcherMessage)
    {
        return dispatcherMessage.StaticValues.ContainsKey(Settings.GetListKeysHasRedis) && dispatcherMessage.StaticValues[Settings.GetListKeysHasRedis].ToSafeBool();
    }

    private async Task<Result> SetCachedResultModel(IBackendCacheService cacheService, IRequestManager requestManager, string keyId, ILogger logger)
    {
        Result result = null;
        var cacheResult = await cacheService.GetKey<string>($"{ConstVariables.CachKeyHeader}:{keyId}");
        if (!string.IsNullOrEmpty(cacheResult))
        {
            var response = cacheResult.JsonDeserialize<Response>();
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
            result = Result.Create(message, response, logger);
        }
        return result;
    }

    private void SetEndPointResponse(DispatcherMessage dispatcherMessage, Result result)
    {
        dispatcherMessage.EndPointResponse = result.ToSafeJson();
        dispatcherMessage.ContentType = ConstVariables.ContetTypeApplicationJson;
    }

    private async Task SetCacheData(DispatcherMessage dispatcherMessage, Response response, IBackendCacheService cacheService)
    {

        TimeSpan timeSpanDifference = DateTimeOffset.FromUnixTimeMilliseconds((long)response.ExpireTime) - DateTime.Now;
        var expireDate = timeSpanDifference.TotalMilliseconds - double.Parse(dispatcherMessage.ApiOptions[Settings.DifferenceOnExpiresInWithPod]);
        var expireTime = TimeSpan.FromMilliseconds(expireDate);//in Milliseconds

        await cacheService.SetKey($"{ConstVariables.CachKeyHeader}:{response.KeyId}", response.ToSafeJson(), expireTime);
    }

    #endregion
}
