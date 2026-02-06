using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;

namespace Mediator.TopUp.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.MediatorInFlowData("Try to create MediateInFlow for TopUp.GetToken.");
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
                dispatcherMessage.EndPointModel.MethodName = "";
                var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";
                string token = await cacheService.GetKey<string>(key);

                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock("TopUpLock");

                    token = await cacheService.GetKey<string>(key);
                    if (!string.IsNullOrWhiteSpace(token))
                        await cacheService.ReleaseLock("TopUpLock");
                    else
                    {
                        var topUpUserName = mediatorOptions["TopUpUsername"];
                        var topUpPassword = mediatorOptions["TopUpPassword"];

                        dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                         {
                             new KeyValuePair<string, string>("password", topUpPassword),
                             new KeyValuePair<string, string>("username", topUpUserName),
                             new KeyValuePair<string, string>("client_id", "TopupAgent"),
                             new KeyValuePair<string, string>("grant_type", "password"),
                         };

                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue("TopUpToken", token);
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("TopUp.GetToken failed.",ex );
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";

                var tokenModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                TimeSpan tokenExpiresIn = TimeSpan.FromSeconds(tokenModel.expires_in - 600);
                var token = tokenModel.token_type + " " + tokenModel.access_token;
                await cacheService.SetAsync(key, token, tokenExpiresIn);
                dispatcherMessage.SetExtraValue("TopUpToken", token);
                cacheService.ReleaseLock("TopUpLock");
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(1197);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccessful = false,
                    RsCode = message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
                logger.MediatorInFlowCatch(ex.Message, ex);
            }
        }
    }
}
