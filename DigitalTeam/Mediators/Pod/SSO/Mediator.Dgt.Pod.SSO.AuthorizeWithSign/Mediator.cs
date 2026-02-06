using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Helpers;
using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Models;
using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign
{
    /// <summary>
    /// ESBDGT-712
    /// دریافت توکن پادی از طریق توکن داتینی
    /// </summary>
    public class Mediator : IMediator
    {
        bool enableRedis = false;
        string dotinToken = string.Empty;
        string tokenHash = string.Empty;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string lockKey = string.Empty;

            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                enableRedis = dispatcherMessage.StaticValues[Settings.EnableRedis].ToSafeBool();
                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var isPure = string.IsNullOrWhiteSpace(impureInputRequest);

                var inputRequest = isPure ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    impureInputRequest.JsonDeserialize<InputRequest>();

                var handShakeKeyId = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.HandShakeKeyId}");
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow HandShakeKeyId:{handShakeKeyId}");
                dotinToken = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.DotinToken}");

                if (enableRedis)
                {
                    tokenHash = dotinToken.HashSHA1(logger);
                    logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow RedisKey:{tokenHash}");

                    Result result = await SetCachedResultModel(cacheService, requestManager, tokenHash);
                    if (result != null)
                    {
                        SetExtraDataAndEndPointResponse(dispatcherMessage, result);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        lockKey = $"{ConstVariables.CacheKey}Lock:{tokenHash}";
                        dispatcherMessage.SetExtraValue(ConstVariables.RedisLockKey, lockKey);

                        await cacheService.GetLock(lockKey);
                        result = await SetCachedResultModel(cacheService, requestManager, tokenHash);

                        if (result != null)
                        {
                            await cacheService.ReleaseLock(lockKey);
                            SetExtraDataAndEndPointResponse(dispatcherMessage, result);
                            dispatcherMessage.IsPreMediationStep = true;
                        }
                    }
                }

                var payloadPartOne = dispatcherMessage.StaticValues[Settings.PayloadPartOne];
                var payloadPartTwo = dispatcherMessage.StaticValues[Settings.PayloadPartTwo];
                var payload = $"{payloadPartOne}: {payloadPartTwo}";

                string signedData = payload.SignSHA256(dispatcherMessage.ApiOptions[Settings.PrivateKey], logger);
                var keyId = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.HandShakeKeyId}");
                var signatureHeaders = dispatcherMessage.StaticValues[Settings.SignatureHeaders];

                var authorizationValue = $"Signature keyId=\"{keyId}\",signature=\"{signedData}\",headers=\"{signatureHeaders}\"";

                var headers = new Dictionary<string, string>
                {
                    { "Authorization", authorizationValue },
                    { "Accept-Language", dispatcherMessage.ApiOptions[Settings.AcceptLanguage] },
                    { "X-Authenticated-User", dotinToken }
                };
                HeaderHelpers.AddHeaders(dispatcherMessage, headers);

                var socialType = dispatcherMessage.ApiOptions[Settings.SocialType];
                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{socialType}", socialType.ToSafeString());

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
            }
            catch (MediatorException)
            {
                if (enableRedis)
                    await cacheService.ReleaseLock(lockKey);

                throw;
            }
            catch (Exception ex)
            {
                if (enableRedis)
                    await cacheService.ReleaseLock(lockKey);

                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateOutFlow");

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("AuthorizeWithSignResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                var result = Result.Create(message, response);
                if (enableRedis)
                    if (result.IsSuccess)
                        if (dispatcherMessage.EndPointResponse.Length < dispatcherMessage.ApiOptions[Settings.CacheLimitSize].ToSafeLong())
                            await SetCacheData(dispatcherMessage, response, cacheService);
                SetExtraDataAndEndPointResponse(dispatcherMessage, result);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
            finally
            {
                if (enableRedis)
                    await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>(ConstVariables.RedisLockKey));
            }
        }

        private async Task<Result> SetCachedResultModel(IBackendCacheService cacheService, IRequestManager requestManager, string handShakeKeyId)
        {
            Result result = null;

            var cacheResult = await cacheService.GetKey<string>($"{ConstVariables.CacheKey}:{handShakeKeyId}");
            if (!string.IsNullOrWhiteSpace(cacheResult))
            {
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                result = Result.Create(message, cacheResult);
            }

            return result;
        }

        private void SetExtraDataAndEndPointResponse(DispatcherMessage dispatcherMessage, Result result)
        {
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
        }

        private async Task SetCacheData(DispatcherMessage dispatcherMessage, Response response, IBackendCacheService cacheService)
        {
            var expireTime = TimeSpan.FromSeconds(response.ExpiresIn.GetValueOrDefault(0) - dispatcherMessage.ApiOptions[Settings.DifferenceOnExpires].ToSafeLong());//in seconds
            await cacheService.SetKey($"{ConstVariables.CacheKey}:{tokenHash}", response.AccessToken.ToSafeString(), expireTime);
        }
    }
}