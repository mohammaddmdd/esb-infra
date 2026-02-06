using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.In.InquiryIbanReceiveCbi.Models;
using Mediator.Ex.In.InquiryIbanReceiveCbi.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2750
namespace Mediator.Ex.In.InquiryIbanReceiveCbi
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.Validate(dispatcherMessage.ApiOptions[MediatorConst.BankIds], dispatcherMessage.ApiOptions[MediatorConst.BankBicCode]);

                if (!dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var useCache) || !useCache.ToSafeBool())
                {

                    SendRequest(dispatcherMessage, OutputRequest.Set(inputRequest));
                    return;
                }

                try
                {
                    var redisKey = $"{MediatorConst.RedisKey}:{inputRequest.Iban}";
                    var cachedData = await requestManager.GetCachedRequest(redisKey, true);

                    if (string.IsNullOrWhiteSpace(cachedData?.Response))
                        SendRequest(dispatcherMessage, OutputRequest.Set(inputRequest));
                    else
                        dispatcherMessage.EndPointResponse = cachedData.Response;
                }
                catch (Exception ex)
                {
                    logger.MediatorInFlowCatch(ex.Message, ex);
                    SendRequest(dispatcherMessage, OutputRequest.Set(inputRequest));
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
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("IbanReceiveResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response is null)
                    throw new MediatorException("IbanReceiveResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (response.RsCode == (int)RsCodeType.SuccessResult && response.ResultData != null)
                    result = Result.CreateSuccess(inputRequest, response);
                else
                    result = Result.CreateUnsuccess(inputRequest, response);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();

                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var useCacheStr) && useCacheStr.ToSafeBool())
                {
                    var validAccountStatusCodes = dispatcherMessage.ApiOptions[MediatorConst.AccountStatusCodes]?.SplitString(",")?.ToList();
                    var useCache = validAccountStatusCodes.Any(a => a.Equals(result.AccountStatus, StringComparison.OrdinalIgnoreCase));
                    if (useCache)
                        useCache = result.AccountOwner.All(x => !string.IsNullOrWhiteSpace(x.LastName));

                    if (useCache)
                    {
                        var cacheItem = new EsbCacheItemModel
                        {
                            CacheKey = $"{MediatorConst.RedisKey}:{inputRequest.Iban}",
                            ExpireTime = TimeSpan.FromHours(dispatcherMessage.ApiOptions[MediatorConst.RedisExpireTime].ToSafeInt()),
                            EsbCacheItem = new EsbCacheItem
                            {
                                CacheDateTime = DateTime.Now,
                                Content_Type = MediatorConst.JsonContentType,
                                Response = dispatcherMessage.EndPointResponse,
                                StatusCode = HttpStatusCode.OK
                            },
                            RequestId = dispatcherMessage.RequestId,
                        };
                        await requestManager.SetRequestCache(cacheItem, dispatcherMessage, true);
                    }
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
        }

        #region PRIVATE METHODS

        private static void SendRequest(DispatcherMessage dispatcherMessage, OutputRequest outputRequest)
        {
            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }
        #endregion
    }
}