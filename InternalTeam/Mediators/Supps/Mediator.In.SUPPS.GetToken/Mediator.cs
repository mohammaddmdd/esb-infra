using System.Net;
using System.Text;
using Mediator.In.SUPPS.GetToken.Helper;
using Mediator.In.SUPPS.GetToken.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.SUPPS.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = await cacheService.GetKey<string>(CommonHelper.tokenKey);
                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock(CommonHelper.lockKey);
                    token = await cacheService.GetKey<string>(CommonHelper.tokenKey);

                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        await cacheService.ReleaseLock(CommonHelper.lockKey);
                        dispatcherMessage.SetExtraValue(CommonHelper.tokenKey, token);
                    }
                    else
                    {
                        dispatcherMessage.UrlEncodeParams = RequestModel.Create(dispatcherMessage);
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue(CommonHelper.tokenKey, token);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(CommonHelper.lockKey);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();

                    StringBuilder tokenObj = new(response.token_type);
                    tokenObj.Append(' ').Append(response.access_token);
                    string token = tokenObj.ToString();

                    var tokenExpiresIn = TimeSpan.FromSeconds(response.expires_in - 600);

                    await cacheService.SetAsync(CommonHelper.tokenKey, token, tokenExpiresIn);

                    dispatcherMessage.SetExtraValue(CommonHelper.tokenKey, token);
                    dispatcherMessage.EndPointResponse = await ResultModel.SetSuccessResult(token, requestManager);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = await ResultModel.SetErrorResultAsync(dispatcherMessage, requestManager, logger);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock(CommonHelper.lockKey);
            }
        }
    }
}
