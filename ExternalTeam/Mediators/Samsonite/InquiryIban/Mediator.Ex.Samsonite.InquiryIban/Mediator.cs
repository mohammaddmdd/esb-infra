using Mediator.Ex.Samsonite.InquiryIban.Helpers;
using Mediator.Ex.Samsonite.InquiryIban.Models;
using Mediator.Ex.Samsonite.InquiryIban.Shares;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;
using HeaderHelper = Mediator.Ex.Samsonite.InquiryIban.Helpers.HeaderHelper;

//ESBEX-3950
namespace Mediator.Ex.Samsonite.InquiryIban
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
            var redisKeyName = string.Empty;
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankIds = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.BankIds);
                var bankBicCode = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.BankBicCode);
                inputRequest.Validate(bankIds, bankBicCode);

                if (useCache)
                {
                    redisKeyName = $"{MediatorConst.RedisKey}:{inputRequest.Iban}";
                    var cachedData = await cacheService.GetKey<string>(redisKeyName);
                    if (string.IsNullOrEmpty(cachedData))
                    {
                        await cacheService.GetLock(redisKeyName);
                        cachedData = await cacheService.GetKey<string>(redisKeyName);

                        if (string.IsNullOrEmpty(cachedData))
                        {
                            var ssoToken = $"Bearer {CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.Token)}";
                            SendRequest(dispatcherMessage, OutputRequest.Set(inputRequest), ssoToken);
                        }
                        else
                        {
                            dispatcherMessage.EndPointResponse = cachedData;
                            await cacheService.ReleaseLock(redisKeyName);
                        }
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = cachedData;
                    }
                }
                else
                {
                    var token = $"Bearer {CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.Token)}";
                    SendRequest(dispatcherMessage, OutputRequest.Set(inputRequest), token);
                }
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
            finally
            {
                if (useCache.ToSafeBool())
                    await cacheService.ReleaseLock(redisKeyName);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useCache = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
            var cacheKey = $"{MediatorConst.RedisKey}:{inputRequest.Iban}";
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("IbanReceiveResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("IbanReceiveResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;

                if (response.Status.Equals(StatusCodeType.SUCCESS.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    result = Result.CreateSuccess(inputRequest, response);
                    if (useCache)
                    {
                        logger.LogInformation($"UseCache:{useCache} CacheKey:{cacheKey}");
                        var expireTime = TimeSpan.FromHours(CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.RedisExpireTime).ToSafeInt());
                        await cacheService.SetAsync(cacheKey, result.ToSafeJson(), expireTime);

                    }
                }
                else
                {
                    result = Result.CreateUnsuccess(inputRequest, response);

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();

            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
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
                    await cacheService.ReleaseLock(cacheKey);
            }
        }

        #region PRIVATE METHODS

        private static void SendRequest(DispatcherMessage dispatcherMessage, OutputRequest outputRequest, string token)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, token }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headersDictionary);
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }
        #endregion
    }
}