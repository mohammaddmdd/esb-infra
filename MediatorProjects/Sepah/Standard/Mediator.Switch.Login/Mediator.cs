using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Mediator.Switch.Login.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Switch.Login.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;
using HeaderHelper = Mediator.Switch.Login.Helpers.HeaderHelper;


namespace Mediator.Switch.Login
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
                dispatcherMessage.EndPointModel.MethodName = "";

                string token = await cacheService.GetKey<string>("SwitchToken");

                if (string.IsNullOrEmpty(token))
                {
                    await cacheService.GetLock("SwitchLoginLock");

                    token = await cacheService.GetKey<string>("SwitchToken");

                    if (string.IsNullOrEmpty(token))
                    {
                        var outputRequest = OutputRequest.Create(SystemSettings.RequestManagerOptions.MediatorOptions["SwitchUsername"], SystemSettings.RequestManagerOptions.MediatorOptions["SwitchPassword"]);

                        dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "application/json";

                        HeaderHelper.AddHeader(dispatcherMessage, "origin", SystemSettings.RequestManagerOptions.MediatorOptions["SwitchOrigin"]);
                    }
                    else
                        SetExtraDataFromCache(dispatcherMessage, token);
                }
                else
                    SetExtraDataFromCache(dispatcherMessage, token);
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock("SwitchLoginLock");
                logger.MediatorInFlowCatch("SwitchToken failed.", ex);
                throw new MediatorException(ex.Message, 0);
            }            
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("ResCookiesUnsuccessHttpCall", 0);

                if (!dispatcherMessage.ResponseCookies.Any())
                    throw new MediatorException("SwitchLoginTokenNotFoundResCookies", 1197);

                var token = new SwitchTokenModel()
                {
                    AccessToken = $"Bearer { CommonHelper.GetValueFromCookiesByName(dispatcherMessage, "accessToken") }",
                    XSRFTOKEN = CommonHelper.GetValueFromCookiesByName(dispatcherMessage, "XSRF-TOKEN"),
                    RefreshToken = CommonHelper.GetValueFromCookiesByName(dispatcherMessage, "refreshToken")
                };

                await cacheService.SetAsync("SwitchToken", token.ToJson(), TimeSpan.FromMinutes(SystemSettings.RequestManagerOptions.MediatorOptions["SwitchTokenExpireTimeInMin"].ToSafeInt()));

                SetExtraData(dispatcherMessage, token);
            }
            catch (MediatorException)
            {               
                throw;
            }
            catch (Exception ex)
            {               
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("SwitchTokenOutFlowExc", 0);
            }
            finally
            {
                await cacheService.ReleaseLock("SwitchLoginLock");
            }
        }

        #region PrivateMethods

        private void SetExtraData(DispatcherMessage dispatcherMessage, SwitchTokenModel tokenObj)
        {
            dispatcherMessage.SetExtraValue("SwitchToken", tokenObj.AccessToken);
            dispatcherMessage.SetExtraValue("XSRF-TOKEN", tokenObj.XSRFTOKEN);
            dispatcherMessage.SetExtraValue("RefreshToken", tokenObj.RefreshToken);
        }

        private void SetExtraDataFromCache(DispatcherMessage dispatcherMessage, string token)
        {
            var tokenObj = token.JsonDeserialize<SwitchTokenModel>();
            SetExtraData(dispatcherMessage, tokenObj);
            dispatcherMessage.IsPreMediationStep = true;
        }

        #endregion       
    }
}
