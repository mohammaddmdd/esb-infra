using Mediator.Ex.Wallet.WalletAuthenticateTrust.Helpers;
using Mediator.Ex.Wallet.WalletAuthenticateTrust.Models;
using Mediator.Ex.Wallet.WalletAuthenticateTrust.Shared;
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
using System.Net;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Ex.Wallet.WalletAuthenticateTrust.Helpers.HeaderHelper;

namespace Mediator.Ex.Wallet.WalletAuthenticateTrust
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string redisLockKey = string.Empty;
            try
            {
                var requestBody = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrWhiteSpace(requestBody))
                    requestBody = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = requestBody.JsonDeserialize<InputRequest>();

                var validHostKeys = dispatcherMessage.ApiOptions[WalletATConst.HostKeyConfig]?.SplitString(",")?.ToList();

                inputRequest.Validate(validHostKeys);

                var redisTokenKey = $"{WalletATConst.TokenWalletName}:{inputRequest.NationalCode}:{inputRequest.MobileNo}";
                var cacheResult = await cacheService.GetKey<string>(redisTokenKey);

                if (string.IsNullOrWhiteSpace(cacheResult))
                {
                    redisLockKey = $"{WalletATConst.TokenWalletLockKey}:{inputRequest.NationalCode}:{inputRequest.MobileNo}";
                    await cacheService.GetLock(redisLockKey);

                    cacheResult = await cacheService.GetKey<string>(redisTokenKey);
                    if (string.IsNullOrWhiteSpace(cacheResult))
                    {
                        dispatcherMessage.SetExtraValue(WalletATConst.RedisLockKeyExtraName, redisLockKey);
                        dispatcherMessage.SetExtraValue(WalletATConst.RedisTokenKeyExtraName, redisTokenKey);

                        CalculateHeaders(inputRequest.HostKey, dispatcherMessage);

                        var outputRequest = OutputRequest.Set(inputRequest);

                        dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                        dispatcherMessage.ContentType = WalletATConst.ApplicationJson;
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    }
                    else
                    {
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)WalletATRsCodeType.SuccessResult), cacheResult);
                        await cacheService.ReleaseLock(redisLockKey);
                    }
                }
                else
                    SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)WalletATRsCodeType.SuccessResult), cacheResult);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(redisLockKey))
                    await cacheService.ReleaseLock(redisLockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode != HttpStatusCode.OK)
                    throw new MediatorException("ResponseStatusIsFailed", (int)WalletATRsCodeType.InvalidServerResponse);

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsNull", (int)WalletATRsCodeType.InvalidServerResponse);

                var redisKey = dispatcherMessage.GetExtraValue<string>(WalletATConst.RedisTokenKeyExtraName);
                TimeSpan? expireTimespan = null;
                var expireTime = dispatcherMessage.ApiOptions[WalletATConst.TokenWalletExpireTimeConfig].ToSafeInt();
                if (expireTime > 0)
                    expireTimespan = TimeSpan.FromMinutes(expireTime);

                var token = $"{CommonHelper.GetConfig(dispatcherMessage, WalletATConst.Bearer)} {dispatcherMessage.EndPointResponse.Replace("\"", string.Empty)}".Trim();
                await cacheService.SetAsync(redisKey, token, expireTimespan);

                dispatcherMessage.SetExtraValue(WalletATConst.TokenWalletName, token);

                dispatcherMessage.EndPointResponse = Result.Create(
                    await requestManager.GetResultMessageByRsCode((int)WalletATRsCodeType.SuccessResult),
                    token).ToJson();

                dispatcherMessage.ContentType = WalletATConst.ApplicationJson;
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
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>(WalletATConst.RedisLockKeyExtraName));
            }
        }

        #region PrivateMethods

        private void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            dispatcherMessage.SetExtraValue(WalletATConst.TokenWalletName, response);
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.EndPointResponse = Result.Create(message, response).ToJson();
        }

        private void CalculateHeaders(string hostKey, DispatcherMessage dispatcherMessage)
        {
            var hostSignature = dispatcherMessage.ApiOptions[WalletATConst.HostSignatureConfig];
            var acceptVersion = dispatcherMessage.ApiOptions[WalletATConst.AcceptVersionConfig];

            var headersDictionary = new Dictionary<string, string>()
            {
                { WalletATConst.HostKeyName , hostKey },
                { WalletATConst.HostSignatureName , hostSignature },
                { WalletATConst.AcceptVersion , acceptVersion }
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
