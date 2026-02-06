using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Text;
using Mediator.Post.GetToken.Helpers;

namespace Mediator.Post.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            var userName = CommonHelper.GetConfig(dispatcherMessage, "PostTokenUsername");
            var password = CommonHelper.GetConfig(dispatcherMessage, "PostTokenPassword");
            var usedCache = CommonHelper.GetConfig(dispatcherMessage, "PostTokenUseCache").ToSafeBool();
            try
            {
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
                string token = await cacheService.GetKey<string>("PostToken");

                if (string.IsNullOrEmpty(token))
                {
                    if (usedCache)
                    {
                        logger.LogInformation("UsedCache:True");
                        await cacheService.GetLock("PostTokenLock");
                        token = await cacheService.GetKey<string>("PostToken");
                        if (!string.IsNullOrEmpty(token))
                            await cacheService.ReleaseLock("PostTokenLock");
                        else
                        {
                            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                            {
                               new KeyValuePair<string, string>( "username", userName ),
                               new KeyValuePair<string, string>( "password", password ),
                               new KeyValuePair<string, string>( "grant_type", "password" ),
                            };
                            var gsbAuth = $"{CommonHelper.GetConfig(dispatcherMessage, "GsbServiceAuthUserName")}:{CommonHelper.GetConfig(dispatcherMessage, "GsbServiceAuthPassword")}";
                            var reqHeaders = new Dictionary<string, string>
                            {
                                 { "Authorization", $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes(gsbAuth))}"}
                            };
                            HeadersHelper.AddHeaders(dispatcherMessage, reqHeaders);
                            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                            dispatcherMessage.HttpMethod = HttpMethodType.Post;
                            return;
                        }
                    }
                    else
                    {
                        logger.LogInformation("UsedCache:False");
                        dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                            {
                               new KeyValuePair<string, string>( "username", userName ),
                               new KeyValuePair<string, string>( "password", password ),
                               new KeyValuePair<string, string>( "grant_type", "password" ),
                            };
                        var gsbAuth = $"{CommonHelper.GetConfig(dispatcherMessage, "GsbServiceAuthUserName")}:{CommonHelper.GetConfig(dispatcherMessage, "GsbServiceAuthPassword")}";
                        var reqHeaders = new Dictionary<string, string>
                            {
                                 { "Authorization", $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes(gsbAuth))}"}
                            };
                        HeadersHelper.AddHeaders(dispatcherMessage, reqHeaders);
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        return;
                    }
                }
                dispatcherMessage.SetExtraValue("PostServiceToken", token);
                dispatcherMessage.IsPreMediationStep = true;
            }

            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (usedCache)
                    await cacheService.ReleaseLock("PostTokenLock");
                logger.MediatorInFlowCatch("PostGetTokenExc", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var options = dispatcherMessage.ApiOptions;
            var usedCache = options["PostTokenUseCache"].ToSafeBool();
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var reponseToken = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    var tokenExpiresIn = TimeSpan.FromSeconds(reponseToken.expires_in - 600);
                    var token = reponseToken.access_token;
                    if (usedCache)
                        await cacheService.SetKey("PostToken", token, tokenExpiresIn);
                    dispatcherMessage.SetExtraValue("PostToken", token);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Post", response.error);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = response.error_description
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("PostTokenOutFlowExc", ex);
                throw new MediatorException("OutFlowExc", 0);
            }
            finally
            {
                if (usedCache)
                    await cacheService.ReleaseLock("PostTokenLock");
            }
        }
    }
}
