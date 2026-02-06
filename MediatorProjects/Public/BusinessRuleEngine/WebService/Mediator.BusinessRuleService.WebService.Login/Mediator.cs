using Mediator.BusinessRule.WebService.Login.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.BusinessRule.WebService.Login.Helpers.HeaderHelper;


namespace Mediator.BusinessRule.WebService.Login
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var key = DashBoardApiTokenConsts.DashboradApiToken;

                var tokenObj = await cacheService.GetKey<string>(key);
                if (string.IsNullOrEmpty(tokenObj))
                {
                    await cacheService.GetLock(DashBoardApiTokenConsts.DashBoardApiLock);
                    tokenObj = await cacheService.GetKey<string>(key);
                    if (string.IsNullOrEmpty(tokenObj))
                        GenerateInflow(dispatcherMessage);
                    else
                        CalculateExteraData(dispatcherMessage, tokenObj);
                }
                else
                    CalculateExteraData(dispatcherMessage, tokenObj);

            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(DashBoardApiTokenConsts.DashBoardApiLock);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    await SetFailedResponse(dispatcherMessage, requestManager, cacheService);
                    return;
                }

                var accessToken = dispatcherMessage.EndPointResponse.JsonDeserialize<string>();

                if (!string.IsNullOrEmpty(accessToken))
                {
                    dispatcherMessage.SetExtraValue(DashBoardApiTokenConsts.DashboradApiToken, accessToken);
                    var expiry = dispatcherMessage.ApiOptions[DashBoardApiTokenConsts.DashboardApiTokenExpireMinute];
                    await cacheService.SetAsync(DashBoardApiTokenConsts.DashboradApiToken, accessToken, TimeSpan.FromMinutes(double.Parse(expiry)));
                    await cacheService.ReleaseLock(DashBoardApiTokenConsts.DashBoardApiLock);
                    //dispatcherMessage.EndPointResponse = response.AccessToken;
                }
                else
                    await SetFailedResponse(dispatcherMessage, requestManager, cacheService);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock(DashBoardApiTokenConsts.DashBoardApiLock);
            }


        }

        #region Private Methods

        private async Task SetFailedResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var message = await requestManager.GetResultMessageByRsCode(0);
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                message.RsCode
            }.ToJson();
            dispatcherMessage.FlowState = false;
            await cacheService.ReleaseLock(DashBoardApiTokenConsts.DashBoardApiLock);
        }



        private void GenerateInflow(DispatcherMessage dispatcherMessage)
        {
            var outputRequest = OutputRequest.Create(
                            dispatcherMessage.ApiOptions[DashBoardApiTokenConsts.UserName],
                            dispatcherMessage.ApiOptions[DashBoardApiTokenConsts.Password]
                            );

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = DashBoardApiTokenConsts.JsonContentType;
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();

            HeaderHelper.Add(dispatcherMessage, DashBoardApiTokenConsts.Accept, DashBoardApiTokenConsts.JsonContentType);
        }


        private void CalculateExteraData(DispatcherMessage dispatcherMessage, string accessToken)
        {
            dispatcherMessage.SetExtraValue(DashBoardApiTokenConsts.DashboradApiToken, accessToken);
            dispatcherMessage.IsPreMediationStep = true;
        }


        #endregion

    }
}
