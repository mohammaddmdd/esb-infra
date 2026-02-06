using Mediator.Fida.GetToken.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

//ESBEX-4133
namespace Mediator.Fida.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
                dispatcherMessage.EndPointModel.MethodName = "";

                string token = string.Empty;

                token = await cacheService.GetKey<string>("FidaToken");

                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock("FidaLock");

                    token = await cacheService.GetKey<string>("FidaToken");
                    if (!string.IsNullOrWhiteSpace(token))
                        await cacheService.ReleaseLock("FidaLock");
                    else
                    {
                        var fidaGrantType = CommonHelper.GetConfig(dispatcherMessage, "FidaGrantType");
                        var fidaUserName = CommonHelper.GetConfig(dispatcherMessage, "FidaUserName");
                        var fidaPassword = CommonHelper.GetConfig(dispatcherMessage, "FidaPassword");

                        dispatcherMessage.SecondaryBodyBytes = Encoding.ASCII.GetBytes($"grant_type={fidaGrantType}&username={fidaUserName}&password={fidaPassword}");
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "text/plain";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue("FidaToken", token);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Fida.GetToken failed.", ex);
            }
            dispatcherMessage.ContentType = "text/plain";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            FidaToken newToken = JsonConvert.DeserializeObject<FidaToken>(dispatcherMessage.EndPointResponse);
            TimeSpan tokenExpiresIn = TimeSpan.FromSeconds(newToken.expires_in - 600);//it means 10 , token will die 5 minutes earlier in Redis .
            string token = newToken.token_type + " " + newToken.access_token;
            await cacheService.SetAsync("FidaToken", token, tokenExpiresIn);
            dispatcherMessage.SetExtraValue("FidaToken", token);

            cacheService.ReleaseLock("FidaLock");
        }
    }
}
