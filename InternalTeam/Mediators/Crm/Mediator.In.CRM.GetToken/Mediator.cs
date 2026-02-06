using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.CRM.GetToken
{
    public class Mediator : IMediator
    {
        private const string crmLockString = "CrmLock";
        private const string tokenString = "CrmToken";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);

                var token = await cacheService.GetKey<string>(tokenString);
                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock(crmLockString);

                    token = await cacheService.GetKey<string>(tokenString);
                    if (!string.IsNullOrWhiteSpace(token))
                        await cacheService.ReleaseLock(crmLockString);
                    else
                    {
                        dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("username", dispatcherMessage.ApiOptions["CrmUserName"]),
                            new KeyValuePair<string, string>("password", dispatcherMessage.ApiOptions["CrmPassword"]),
                            new KeyValuePair<string, string>("grant_type", dispatcherMessage.ApiOptions["CrmGrantType"])
                        };

                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue(tokenString, token);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(crmLockString);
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
                    await cacheService.SetAsync(tokenString, token, tokenExpiresIn);
                    dispatcherMessage.SetExtraValue(tokenString, token);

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
                await cacheService.ReleaseLock(crmLockString);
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
