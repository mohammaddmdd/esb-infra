using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.MrIos.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);

            try
            {
                string key = "mrIosToken";

                var token = await cacheService.GetKey<string>(key);
                if (string.IsNullOrEmpty(token))
                {
                    await cacheService.GetLock("MrIosLock");

                    token = await cacheService.GetKey<string>(key);

                    if (!string.IsNullOrEmpty(token))
                    {
                        await cacheService.ReleaseLock("MrIosLock");
                        dispatcherMessage.SetExtraValue("MrIosToken", token);
                    }
                    else
                    {
                        var mediatorOptions = await requestManager.GetMediatorServiceOptions();

                        var password = mediatorOptions["MrIosApiPassword"];
                        var secretKey = mediatorOptions["MrIosSecretKey"];

                        dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>( "api_pass",password ),
                            new KeyValuePair<string, string>( "secret_key",secretKey ),
                            new KeyValuePair<string, string>( "function","token" ),
                        };
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        return;
                    }
                }
                dispatcherMessage.SetExtraValue("MrIosToken", token);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("MrIosTokenFailed.", ex);
                // good or not ?
                await cacheService.ReleaseLock("MrIosLock");
                throw new MediatorException("MrIosTokenFailed", 0);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (response.status.ToLower() == "ok")
                {
                    var tokenExpiresIn = TimeSpan.FromMinutes(29);
                    await cacheService.SetAsync("mrIosToken", response.token, tokenExpiresIn);
                    dispatcherMessage.SetExtraValue("MrIosToken", response.token);
                    dispatcherMessage.EndPointResponse = response.token;
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    var message = await requestManager.GetThirdPartyResultMessages("MrIos", response.status);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                }
                await cacheService.ReleaseLock("MrIosLock");
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock("MrIosLock");
                logger.MediatorOutFlowCatch("MrIosTokenFailed.", ex);
                throw new MediatorException("OutflowException",0);
            }

        }
    }
}
