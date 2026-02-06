using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Pod.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
            dispatcherMessage.EndPointModel.MethodName = "";
            //dispatcherMessage.requ
            var podUserName = mediatorOptions["PodUsername"];
            string key = podUserName + "-TavanirToken";
            string token = await cacheService.GetKey<string>(key);

            if (string.IsNullOrWhiteSpace(token))
            {
                await cacheService.GetLock("TavanirLock");
                token = await cacheService.GetKey<string>(key);
                if (!string.IsNullOrWhiteSpace(token))
                    await cacheService.ReleaseLock("TavanirLock");
                else
                {
                    var podPassword = mediatorOptions["PodPassword"];
                    var AuthenticateApiKey = mediatorOptions["TavanirScApiKey"];
                    var podToken = mediatorOptions["PodToken"];
                    var AuthenticateProductId = mediatorOptions["TavanirScProductId"];
                    var bodyObject = new
                    {
                        username = podUserName,
                        password = podPassword
                    };

                    if (!dispatcherMessage.RequestHeaders.ContainsKey("_token_"))
                        dispatcherMessage.RequestHeaders.Add("_token_", new string[] { podToken });
                    else
                        dispatcherMessage.RequestHeaders["_token_"] = new string[] { podToken };

                    if (!dispatcherMessage.RequestHeaders.ContainsKey("_token_issuer_"))
                        dispatcherMessage.RequestHeaders.Add("_token_issuer_", new string[] { "1" });
                    else
                        dispatcherMessage.RequestHeaders["_token_issuer_"] = new string[] { "1" };

                    dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                         new KeyValuePair<string, string>("scProductId",AuthenticateProductId ),
                         new KeyValuePair<string, string>("scApiKey", AuthenticateApiKey),
                         new KeyValuePair<string, string>("body", bodyObject.ToJson()),
                    };
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    return;
                }
            }
            dispatcherMessage.SetExtraValue("TavanirToken", token);
            dispatcherMessage.IsPreMediationStep = true;
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            var podUserName = mediatorOptions["PodUsername"];
            string key = podUserName + "-TavanirToken";

            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
            var tokenModel = model.result.result.JsonDeserialize<TokenModel>();
            if (tokenModel.data == null)
            {
                dispatcherMessage.FlowState = false;
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    RsCode = 0,
                    Message = tokenModel.error.First().errorMsg
                }.ToJson();
            }
            else
            {
                var expireDate = Convert.ToDateTime(tokenModel.data.expireDate.Replace('T', ' ').Replace('Z', ' '));
                TimeSpan tokenExpiresIn = expireDate - DateTime.Now;
                var token = "Bearer " + tokenModel.data.token;
                await cacheService.SetAsync(key, token, tokenExpiresIn);
                dispatcherMessage.SetExtraValue("TavanirToken", token);

                cacheService.ReleaseLock("TavanirLock");
            }
        }
    }
}
