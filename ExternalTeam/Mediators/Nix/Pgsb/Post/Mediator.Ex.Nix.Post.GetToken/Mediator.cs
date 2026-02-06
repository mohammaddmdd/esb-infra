using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Nix.Post.GetToken.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Nix.Post.GetToken.Helpers;
using Mediator.Ex.Nix.Post.GetToken.Models;
using Mediator.Ex.Nix.Post.GetToken.Shared;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

//ESBEX-3301
namespace Mediator.Ex.Nix.Post.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var usedCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PostTokenUseCache).ToSafeBool();

            try
            {
                var userName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.NixPostTokenUserName);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.NixPostTokenPassword);
                var grantType = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.NixPostTokenGrantType);

                logger.LogInformation($"UsedCache:{usedCache}");

                if (usedCache)
                {
                    var tokenResponse = await cacheService.GetKey<string>(MediatorConst.PostToken);

                    if (string.IsNullOrWhiteSpace(tokenResponse))
                    {
                        await cacheService.GetLock(MediatorConst.PostTokenLock);
                        tokenResponse = await cacheService.GetKey<string>(MediatorConst.PostToken);

                        if (string.IsNullOrWhiteSpace(tokenResponse))
                        {
                            var outputRequest = OutputRequest.Create(userName, password, grantType);
                            SetRequest(dispatcherMessage, outputRequest);

                            var userKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                            var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);

                            CalculateHeader(dispatcherMessage, userKeyValue, bundleId);
                        }
                        else
                        {
                            SendResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), tokenResponse);
                            await cacheService.ReleaseLock(MediatorConst.PostTokenLock);
                        }
                    }
                    else
                        SendResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), tokenResponse);

                }
                else
                {
                    var outputRequest = OutputRequest.Create(userName, password, grantType);
                    SetRequest(dispatcherMessage, outputRequest);

                    var userKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                    var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);

                    CalculateHeader(dispatcherMessage, userKeyValue, bundleId);
                }

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (usedCache)
                    await cacheService.ReleaseLock(MediatorConst.PostTokenLock);

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var usedCache = dispatcherMessage.ApiOptions[MediatorConst.PostTokenUseCache].ToSafeBool();
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (response.Result?.Status != null)
                    {
                        var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                        var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                        if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()) && response.Result.Data != null)
                        {
                            var resultData = response.Result.Data;
                    if (resultData.ExpiresIn == null || resultData.ExpiresIn <= 0)
                        throw new MediatorException("PostTokeExpireinIsNull", (int)RsCodeType.InvalidServerResponse);

                    if (string.IsNullOrWhiteSpace(resultData.AccessToken))
                        throw new MediatorException("PostTokeAccessTokenIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    if (usedCache)
                    {
                        var tokenExpiresIn = TimeSpan.FromSeconds(resultData.ExpiresIn.GetValueOrDefault() - 600);
                        var redisData = RedisData.Create(resultData);
                        await cacheService.SetKey(MediatorConst.PostToken, redisData.ToSafeJson(), tokenExpiresIn);
                    }

                    dispatcherMessage.SetExtraValue(MediatorConst.PostToken, $"{resultData.TokenType} {resultData.AccessToken}");
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, resultData);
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
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                        result = Result.Create(message);
                    }
                }
                else
                {
                    if (response.Result?.Status != null && !string.IsNullOrWhiteSpace(response.Result?.Status?.Message) && response.Result.Status.Message.Contains(MediatorConst.ErorDescription, StringComparison.OrdinalIgnoreCase))
                    {
                        var failedResponse = response.Result.Status.Message.JsonDeserialize<FailedResponse>();
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, failedResponse?.Error);
                        result = Result.Create(message, failedResponse);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, RsCodeType.InvalidServerResponse.ToSafeString());
                        result = Result.Create(message);
                    }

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
                logger.MediatorOutFlowCatch("PostTokenOutFlowExc", ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
            finally
            {
                if (usedCache)
                    await cacheService.ReleaseLock(MediatorConst.PostTokenLock);
            }
        }

        #region Private Methods

        private static void SetRequest(DispatcherMessage dispatcherMessage, List<KeyValuePair<string, string>> outputRequest)
        {
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = MediatorConst.UrlencodedContentType;
            dispatcherMessage.UrlEncodeParams = outputRequest;
        }

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.UserKey,userKey },
                { MediatorConst.BundleIdKey,bundleId},
                { MediatorConst.ContentType,MediatorConst.UrlencodedContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static void SendResultFromCache(DispatcherMessage dispatcherMessage, Message message, string tokenResponse)
        {
            var redisData = tokenResponse.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Create(message, redisData).ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.PostToken, $"{redisData.TokenType} {redisData.AccessToken}");
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = "application/json";
        }

        #endregion

    }
}