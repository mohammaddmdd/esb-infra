using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Safteh.Token.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Safteh.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = await cacheService.GetKey<string>("SaftehToken");

                if (string.IsNullOrEmpty(token))
                {
                    await cacheService.GetLock("SaftehToken");
                    token = await cacheService.GetKey<string>("SaftehToken");

                    if (string.IsNullOrEmpty(token))
                    {
                        var outputRequest = OutputRequest.Set(
                            dispatcherMessage.ApiOptions["SaftehTerminalId"].ToSafeInt(),
                            dispatcherMessage.ApiOptions["SaftehUserName"],
                            dispatcherMessage.ApiOptions["SaftehPassword"]
                            );

                        dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/json";
                    }
                    else
                    {
                        SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
                        await cacheService.ReleaseLock("SaftehToken");
                    }
                }
                else
                    SetResultFromCach(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1), token);
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock("SaftehToken");
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response?.Info == null)
                    throw new MediatorException("SimataTokenResponseNull", 4129);

                if (response.ResCode != 1 || string.IsNullOrEmpty(response.Info.Token) || response.Info.Ttl.GetValueOrDefault(0) == 0)
                    throw new MediatorException("SimataGetTokenFailed", 3563);

                var tokenExpiresIn = TimeSpan.FromHours((int)response.Info.Ttl) - TimeSpan.FromMinutes(dispatcherMessage.StaticValues["DecreaseCacheTokenTime"].ToSafeInt());
                var redisData = RedisData.Set(response);
                await cacheService.SetAsync("SaftehToken", redisData.ToJson(), tokenExpiresIn);

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(1), redisData).ToJson();
                dispatcherMessage.SetExtraValue("SaftehToken", redisData.Token);
                dispatcherMessage.ContentType = "application/json";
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
                await cacheService.ReleaseLock("SaftehToken");
            }
        }

        #region Private Methods

        private void SetResultFromCach(DispatcherMessage dispatcherMessage, Message message, string response)
        {
            var redisData = response.JsonDeserialize<RedisData>();
            dispatcherMessage.EndPointResponse = Result.Set(message, redisData).ToJson();
            dispatcherMessage.SetExtraValue("SaftehToken", redisData.Token);
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.ContentType = "application/json";
        }

        #endregion
    }
}
