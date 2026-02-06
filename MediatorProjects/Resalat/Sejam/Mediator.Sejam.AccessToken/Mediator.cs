using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Sejam.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);

                var key = "SejamToken";
                string token = await cacheService.GetKey<string>(key);

                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock("SejamLock");

                    token = await cacheService.GetKey<string>(key);
                    if (!string.IsNullOrWhiteSpace(token))
                        await cacheService.ReleaseLock("SejamLock");
                    else
                    {
                        dispatcherMessage.SecondaryBodyBytes = new SejamRequestModel
                        {
                            username = mediatorOptions["SejamUsername"],
                            password = mediatorOptions["SejamPassword"]
                        }.ToJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/json-patch+json";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue("SejamToken", token);
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Sejam.GetToken failed.", ex);
                throw new MediatorException("GetSejamTokenFailed", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                        await SetTokenForSuccessResponseAsync(dispatcherMessage, cacheService, logger);
                        break;

                    case HttpStatusCode.RequestTimeout:
                        OnTimeOutResponse(dispatcherMessage, logger);
                        break;

                    case HttpStatusCode.ServiceUnavailable:
                        OnUnavailableService(dispatcherMessage, logger);
                        break;
                    
                    default:
                        OnOtherResponses(dispatcherMessage, logger);
                        break;
                }  
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("GetSejamTokenFailed", ex);
                throw new MediatorException("GetSejamTokenFailed", 0);
            }
            finally
            {
                await cacheService.ReleaseLock("SejamLock");
            }
        }

        #region private methods
        
        private void OnOtherResponses(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<SejamResponseModel>();
            dispatcherMessage.FlowState = false;
        }

        private void OnUnavailableService(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            dispatcherMessage.FlowState = false;
            dispatcherMessage.EndPointResponse = new SejamResponseModel
            {
                error = new Error { errorCode = "503", customMessage = "ServiceUnavailable" }
            }.ToJson();
        }

        private void OnTimeOutResponse(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            dispatcherMessage.FlowState = false;
            dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;

            dispatcherMessage.EndPointResponse = new SejamResponseModel
            {
                error = new Error { errorCode = "408", customMessage = "Timeout" }
            }.ToJson();

        }

        private async Task SetTokenForSuccessResponseAsync(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService, ILogger logger)
        {
            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SejamResponseModel>();

            if (response.data != null)
            {
                var token = "bearer " + response.data.accessToken;
                var validTokenTime = DateTime.Parse(response.data.ttl).TimeOfDay.TotalSeconds;
                var tokenExpiresIn = TimeSpan.FromSeconds(validTokenTime - 600);

                var key = "SejamToken";

                await cacheService.SetAsync(key, token, tokenExpiresIn);
                dispatcherMessage.SetExtraValue("SejamToken", token);
                dispatcherMessage.EndPointResponse = token;
                dispatcherMessage.IsPreMediationStep = true;
                return;
            }
            else
            {
                dispatcherMessage.FlowState = false;
                dispatcherMessage.EndPointResponse = new SejamResponseModel
                {
                    error = new Error { errorCode = "500", customMessage = "InternalServerError" }
                }.ToJson();
            }
        }
        #endregion

    }
}
