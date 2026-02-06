using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Hrm.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string erpLockname = string.Empty;
            string erpTokenKeyName = string.Empty;  
            string userName = string.Empty;
            string password = string.Empty;  
            string grantType = string.Empty;  

            try
            {

                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);

                if (dispatcherMessage.StaticValues.TryGetValue("ErpLockName", out var hrmLock) && !string.IsNullOrEmpty(hrmLock))
                    erpLockname = hrmLock.ToSafeString();   
                else
                {
                    logger.LogError($"StaticValueNotFoundOrIsEmpty: ErpLockName"); 
                    var msg = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(msg); 
                }

                if (dispatcherMessage.StaticValues.TryGetValue("ErpTokenName", out var erpToken) && !string.IsNullOrEmpty(erpToken))
                    erpTokenKeyName = erpToken.ToSafeString();
                else
                {
                    logger.LogError($"StaticValueNotFoundOrIsEmpty: ErpTokenName");
                    var msg = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(msg);
                }

                if (dispatcherMessage.StaticValues.TryGetValue("ErpUserName", out var erpUsername) && !string.IsNullOrEmpty(erpUsername))
                    userName = erpUsername.ToSafeString();
                else
                {
                    logger.LogError($"StaticValueNotFoundOrIsEmpty: ErpUserName");
                    var msg = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(msg);
                }

                if (dispatcherMessage.StaticValues.TryGetValue("ErpPassword", out var erpPassword) && !string.IsNullOrEmpty(erpPassword))
                    password = erpPassword.ToSafeString();
                else
                {
                    logger.LogError($"StaticValueNotFoundOrIsEmpty: ErpPassword");
                    var msg = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(msg);
                }

                if (dispatcherMessage.StaticValues.TryGetValue("ErpGrantType", out var erpGrantType) && !string.IsNullOrEmpty(erpGrantType))
                    grantType = erpGrantType.ToSafeString();
                else
                {
                    logger.LogError($"StaticValueNotFoundOrIsEmpty: ErpGrantType");
                    var msg = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(msg);
                }

                var token = await cacheService.GetKey<string>(erpTokenKeyName);
                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock(erpLockname);

                    token = await cacheService.GetKey<string>(erpTokenKeyName);
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        await cacheService.ReleaseLock(erpLockname);
                    }
                    else
                    {
                        dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("username", userName),
                            new KeyValuePair<string, string>("password",password),
                            new KeyValuePair<string, string>("grant_type", grantType)
                        };

                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue(erpTokenKeyName, token);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(erpLockname);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();

                    var token = "Bearer " + response.access_token;
                    var tokenExpiresIn = TimeSpan.FromSeconds(response.expires_in - 600);
                    await cacheService.SetAsync(dispatcherMessage.StaticValues.GetValue("ErpTokenName"), token, tokenExpiresIn);
                    dispatcherMessage.SetExtraValue(dispatcherMessage.StaticValues.GetValue("ErpTokenName"), token);

                }
                else
                {
                    if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                    {
                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                        var message = await requestManager.GetResultMessageByRsCode(1015);
                        dispatcherMessage.EndPointResponse = SetErrorResult(message, response.error_description);
                    }
                    else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(805);
                        dispatcherMessage.EndPointResponse = SetErrorResult(message);
                    }
                    else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(804);
                        dispatcherMessage.EndPointResponse = SetErrorResult(message);
                    }
                    dispatcherMessage.FlowState = false;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock(dispatcherMessage.StaticValues.GetValue("ErpLockName"));
            }
        }

        private string SetErrorResult(Message message, string errorMessage = null)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage ?? message.FaMessage
            }.ToJson();
        }
    }
}
