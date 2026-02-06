using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.Helpers.HeadersHelper;

namespace Mediator.Dgt.PodDgt.AsreDadeGetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var lockKey = string.Empty;
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromSeconds(dispatcherMessage.StaticValues[ConstVariables.TotalApiProgressTimeOut].ToSafeInt());
                lockKey = ConstVariables.RedisLock;
                var redisKey = $"{ConstVariables.RedisPodDgtAsreDadeToken}";
                var completeAuthObj = await cacheService.GetKey<string>(redisKey);
                if (string.IsNullOrEmpty(completeAuthObj))
                {
                    await cacheService.GetLock(lockKey);
                    completeAuthObj = await cacheService.GetKey<string>(redisKey);

                    if (string.IsNullOrEmpty(completeAuthObj))
                    {
                        var headersKeyValues = new Dictionary<string, string>
                        {
                            {ConstVariables.KeyContentType,ConstVariables.ValueContentType},
                            {ConstVariables.KeyToken,dispatcherMessage.ApiOptions[ConstVariables.ValueToken]},
                            {ConstVariables.KeyTokenIsseur,dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer]}
                        };
                        HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
                        var keyPairSrcProductId = new KeyValuePair<string, string>(ConstVariables.KeyScProductId, dispatcherMessage.StaticValues[ConstVariables.ScProductId]);
                        var scApiKey = new KeyValuePair<string, string>(ConstVariables.KeyScApiKeyAsreDade, dispatcherMessage.ApiOptions[ConstVariables.ValueScApiKeyAsreDade]);

                        dispatcherMessage.UrlEncodeParams = OutputRequest.CreateRequest(keyPairSrcProductId, scApiKey);

                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    }
                    else
                        SetNextStepExtraValue(dispatcherMessage, completeAuthObj);
                }
                else
                    SetNextStepExtraValue(dispatcherMessage, completeAuthObj);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(lockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null || string.IsNullOrEmpty(response.Result?.Result))
                    throw new MediatorException("AsreDadeGetTokenResNull", 0);

                var message = !response.HasError.GetValueOrDefault(true)
                                   ? await requestManager.GetResultMessageByRsCode(1)
                                   : await requestManager.GetThirdPartyResultMessages("PodIpg", response?.ErrorCode);

                if (message.RsCode != 1)
                    throw new MediatorException("AsreDadeGetTokenResUnSuccess", message.RsCode);


                ResponseAuthorization responseAuthorization = null;
                try
                {
                    responseAuthorization = JsonConvert.DeserializeObject<ResponseAuthorization>(response.Result.Result);
                }
                catch (Exception ex)
                {
                    throw new MediatorException("PodBillInquiryIsNotDeserializeable", (int)RsCodeType.UnknownError);
                }

                if (string.IsNullOrEmpty(responseAuthorization?.TokenType) || string.IsNullOrEmpty(responseAuthorization?.AccessToken))
                    throw new MediatorException("AsreDadeGetTokenAccessTokenNull", (int)RsCodeType.UnknownError);

                string authorizationValue = $"{responseAuthorization.TokenType} {responseAuthorization.AccessToken}";

                dispatcherMessage.SetExtraValue(ConstVariables.PodDgtAuth, authorizationValue);
                await cacheService.SetKey(
                    ConstVariables.RedisPodDgtAsreDadeToken,
                    authorizationValue,
                    TimeSpan.FromSeconds(
                        (responseAuthorization.ExpirationTime.Value - dispatcherMessage.StaticValues[ConstVariables.PodDiffTimeOnExpiration].ToSafeLong())
                        ));
                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock(ConstVariables.RedisLock);
            }
        }

        private void SetNextStepExtraValue(DispatcherMessage dispatcherMessage, string completeAuthObj)
        {
            dispatcherMessage.SetExtraValue(ConstVariables.PodDgtAuth, completeAuthObj);
            dispatcherMessage.IsPreMediationStep = true;
        }
    }
}
