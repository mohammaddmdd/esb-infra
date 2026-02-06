using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Psp.ShopGetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var username = mediatorOptions["ShopUsername"];
                var password = mediatorOptions["ShopPassword"];
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
                string token = await cacheService.GetKey<string>("ShopToken");

                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock("ShopTokenLock");

                    token = await cacheService.GetKey<string>("ShopToken");
                    if (!string.IsNullOrWhiteSpace(token))
                        await cacheService.ReleaseLock("ShopTokenLock");
                    else
                    {
                        dispatcherMessage.SecondaryBodyBytes = new
                        {
                            username,
                            password
                        }.ToJson().ConvertToBytes();

                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/json";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue("ShopServiceToken", token);
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock("ShopTokenLock");
                logger.MediatorInFlowCatch("ShopGetToken failed.", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var model = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    TimeSpan tokenExpiresIn = TimeSpan.FromMinutes(300) - TimeSpan.FromMinutes(2);
                    var token = "Bearer " + model.Token;
                    await cacheService.SetAsync("ShopToken", token, tokenExpiresIn);
                    dispatcherMessage.SetExtraValue("ShopServiceToken", token);
                    await cacheService.ReleaseLock("ShopTokenLock");
                }
                else
                {
                    await cacheService.ReleaseLock("ShopTokenLock");
                    throw new MediatorException("GetTokenFailed", 0);
                }
            }
            catch (MediatorException ex)
            {
                await cacheService.ReleaseLock("ShopTokenLock");
                logger.MediatorOutFlowCatch("MediatorOutflowExc", ex);
                throw;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock("ShopTokenLock");
                logger.MediatorOutFlowCatch("ShopTokenOutFlowExc", ex);
                throw new MediatorException("OutFlowExc", 0);
            }
        }
    }
}
