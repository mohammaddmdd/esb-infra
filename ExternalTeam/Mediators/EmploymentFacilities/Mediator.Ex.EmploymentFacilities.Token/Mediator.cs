using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.EmploymentFacilities.Token.Helpers;
using Mediator.Ex.EmploymentFacilities.Token.Shared;
using Mediator.Ex.EmploymentFacilities.Token.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

//ESBEX-2862
namespace Mediator.Ex.EmploymentFacilities.Token
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();

            try
            {
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UsernameValue);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PasswordValue);

                if (!useCache)
                {
                    var outputRequest = OutputRequest.Create(username, password);
                    SendRequest(dispatcherMessage, outputRequest);
                }
                else
                {
                    var token = await cacheService.GetKey<string>(MediatorConst.EmploymentFacilitiesToken);
                    if (!string.IsNullOrWhiteSpace(token))
                        SendResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                    else
                    {
                        await cacheService.GetLock(MediatorConst.EmploymentFacilitiesTokenLock);
                        token = await cacheService.GetKey<string>(MediatorConst.EmploymentFacilitiesToken);
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            SendResultFromCache(dispatcherMessage, await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), token);
                            await cacheService.ReleaseLock(MediatorConst.EmploymentFacilitiesTokenLock);
                        }
                        else
                        {
                            var outputRequest = OutputRequest.Create(username, password);
                            SendRequest(dispatcherMessage, outputRequest);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.EmploymentFacilitiesTokenLock);

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EmploymentFacilitiesResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("EmploymentFacilitiesResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                if (response.StatusCode is null || response.StatusCode != (int)ProviderRsCodeType.SuccessResult || response.Result?.ErrorCode is null || response.Result.ErrorCode != (int)ProviderRsCodeType.SuccessResult)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Set(message);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(response.Result.Data?.Token))
                        throw new MediatorException("EmploymentFacilitiesResponseTokenIsNull", (int)RsCodeType.InvalidServerResponse);

                    if (useCache)
                    {
                        TimeSpan? expireTimespan = null;
                        var expireTime = dispatcherMessage.ApiOptions[MediatorConst.TokenExpireTime].ToSafeInt();

                        if (expireTime > 0)
                            expireTimespan = TimeSpan.FromHours(expireTime);

                        await cacheService.SetAsync(MediatorConst.EmploymentFacilitiesToken, response.Result.Data.Token, expireTimespan);
                    }

                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Set(message, response.Result.Data);

                    dispatcherMessage.SetExtraValue(MediatorConst.EmploymentFacilitiesToken, response.Result.Data.Token);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
            finally
            {
                if (useCache)
                    await cacheService.ReleaseLock(MediatorConst.EmploymentFacilitiesTokenLock);
            }
        }

        #region PrivateMethod

        private static void SendRequest(DispatcherMessage dispatcherMessage, OutputRequest outputRequest)
        {
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        private static void SendResultFromCache(DispatcherMessage dispatcherMessage, Message message, string token)
        {                                                                        
            var result = Result.SetRedis(message, token);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.SetExtraValue(MediatorConst.EmploymentFacilitiesToken, token);
            dispatcherMessage.IsPreMediationStep = true;
        }

        #endregion
    }
}