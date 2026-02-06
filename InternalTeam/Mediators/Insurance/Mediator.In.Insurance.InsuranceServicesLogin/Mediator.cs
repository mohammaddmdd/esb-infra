using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Insurance.InsuranceServicesLogin.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Insurance.InsuranceServicesLogin
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(double.Parse(dispatcherMessage.ApiOptions["InsuranceRetryLoginTimeMinutes"]));
                var sessionId = await cacheService.GetKey<string>("InsuranceSessionIdKey");

                if (string.IsNullOrEmpty(sessionId))
                {
                    await cacheService.GetLock("LoginLock");
                    sessionId = await cacheService.GetKey<string>("InsuranceSessionIdKey");

                    if (!string.IsNullOrEmpty(sessionId))
                        await cacheService.ReleaseLock("LoginLock");
                    else
                    {
                        SendRequestToInsurance(dispatcherMessage);
                        return;
                    }
                }
                dispatcherMessage.SetExtraValue("Cookie", sessionId);

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock("LoginLock");
                throw;
            }
            catch (Exception exception)
            {
                await cacheService.ReleaseLock("LoginLock");
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (dispatcherMessage.ResponseCookies != null && dispatcherMessage.ResponseCookies.Any())
                    {
                        var cookie = string.Format("{0}={1}", dispatcherMessage.ResponseCookies[0].Name, dispatcherMessage.ResponseCookies[0].Value);
                        dispatcherMessage.SetExtraValue("Cookie", cookie);

                        var expiry = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
                        await cacheService.SetAsync("InsuranceSessionIdKey", cookie, TimeSpan.FromMinutes(double.Parse(expiry)));

                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(804);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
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
                await cacheService.ReleaseLock("LoginLock");
                dispatcherMessage.ContentType = "application/json";
            }
        }
        #region Private Methods
        private byte[] GenerateRequestBody(DispatcherMessage dispatcherMessage)
        {

            var RequestBody = new Dictionary<string, string>
                {
                   { "username",dispatcherMessage.ApiOptions["InsuranceUsername"]},
                   { "password",dispatcherMessage.ApiOptions["InsurancePassword"]}
                };

            return RequestBody.ToJson().ConvertToBytes();

        }
        private void SendRequestToInsurance(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(dispatcherMessage);
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }
        #endregion
    }
}