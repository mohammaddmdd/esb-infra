
using Apache.NMS;
using Mediator.Ex.Samat.RelationshipsV3.Extensions;
using Mediator.Ex.Samat.RelationshipsV3.Helpers;
using Mediator.Ex.Samat.RelationshipsV3.Models;
using Mediator.Ex.Samat.RelationshipsV3.Shared;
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

//ESBEX-4003- ESBEX-4209
namespace Mediator.Ex.Samat.RelationshipsV3
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                TimeSpan? expireTime = null;
                if (dispatcherMessage.RequestHeaders.Any(x => x.Key.Equals(MediatorConst.ExpireTime, StringComparison.OrdinalIgnoreCase)))
                {
                    expireTime = CommonHelper.ConvertExpTimePatternToTimeSpan(dispatcherMessage.RequestHeaders[MediatorConst.ExpireTime].FirstOrDefault(), logger);
                    logger.MediatorInFlowData($"ConvertExpTimePatternToTimeSpan. expireTime:{expireTime}");
                }

                var useCache = UseCache.WithOutCache;

                if (CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsUseCache).ToSafeBool() && dispatcherMessage.RequestHeaders.Any(x => x.Key.Equals(MediatorConst.UseCache)))
                {
                    var useCacheValue = dispatcherMessage.RequestHeaders[MediatorConst.UseCache].FirstOrDefault();
                    var isCacheHeaderValid = Enum.TryParse(useCacheValue, true, out useCache) && Enum.IsDefined(typeof(UseCache), useCache);

                    if (!isCacheHeaderValid)
                        throw new MediatorException($"UseCacheHeaderIsInvalid:{useCache}", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                        {
                            new()
                            {
                                Code = (int)RsCodeType.InvalidValue,
                                ParamName = MediatorConst.UseCache,
                                ParamPath = MediatorConst.Headers,
                                Values = new List<object>() { useCacheValue }
                            }
                        });

                    if (useCache == UseCache.WithCache || useCache == UseCache.OnlyCache)
                    {
                        var redisKey = $"{MediatorConst.CacheKey}:{inputRequest.NationalIdOrLegalId}";
                        var cacheResult = await requestManager.GetCachedRequest(redisKey);
                        if (!string.IsNullOrWhiteSpace(cacheResult?.Response))
                        {
                            var responseHeaders = new Dictionary<string, string>
                            {
                                { MediatorConst.CacheDateTime, cacheResult.CacheDateTime.ToPersianDate()  },
                                { MediatorConst.FromCache,  "true" }
                            };
                            HeadersHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);

                            dispatcherMessage.SetExtraValue(MediatorConst.FromCache, "true");
                            dispatcherMessage.SetExtraValue(MediatorConst.CacheDateTime, cacheResult.CacheDateTime.ToPersianDate());
                            var result = cacheResult.Response.JsonDeserialize<Result>().ToSafeJson();
                            dispatcherMessage.EndPointResponse = result;

                            dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", result);
                            dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                        }
                        else
                        {
                            if (useCache == UseCache.OnlyCache)
                            {
                                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                                dispatcherMessage.EndPointResponse = Result.Set(message, null).ToSafeJson();
                                var responseHeaders = new Dictionary<string, string>
                                {
                                    { MediatorConst.CacheDateTime, DateTime.Now.ToPersianDate()  },
                                    { MediatorConst.FromCache,  "true" }
                                };
                                HeadersHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);
                                dispatcherMessage.SetExtraValue(MediatorConst.FromCache, "true");
                                dispatcherMessage.SetExtraValue(MediatorConst.CacheDateTime, DateTime.Now.ToPersianDate());
                                return;
                            }
                        }
                    }
                }
                dispatcherMessage.SetExtraValue(MediatorConst.UseCache, useCache);
                dispatcherMessage.SetExtraValue(MediatorConst.ExpireTime, expireTime);
                dispatcherMessage.SetExtraValue(MediatorConst.NationalIdOrLegalId, inputRequest.NationalIdOrLegalId);

                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();

                var sendByQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SendByQueue).ToSafeBool();
                if (sendByQueue)
                    SendQueueRequest(dispatcherMessage, outputRequest);
                else
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CalculateHeader(dispatcherMessage);

            }
            catch (MediatorException)
            {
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
                    throw new MediatorException("SamatResponseV3IsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SamatResponseV3IsNull", (int)RsCodeType.InvalidServerResponse);

                if (response.Success is null)
                    throw new MediatorException("SamatResponseV3SuccessIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;
                if (response.Success.GetValueOrDefault(false))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Set(message, response);

                    if (dispatcherMessage.GetExtraValue<UseCache>(MediatorConst.UseCache) == UseCache.WithCache)
                    {
                        var expireTime = dispatcherMessage.GetExtraValue<TimeSpan?>(MediatorConst.ExpireTime);
                        if (expireTime is null)
                        {
                            var expireInMinutes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.RedisExpireTime).ToSafeDouble();
                            expireTime = TimeSpan.FromMinutes(expireInMinutes);
                        }

                        var nationalCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.NationalIdOrLegalId);
                        await SetResponseInCache(dispatcherMessage, requestManager, nationalCode, result, expireTime.GetValueOrDefault(), logger);
                    }
                }
                else
                {
                    var errors = new List<ErrorItem>
                    {
                        new ErrorItemWithValue { Code = response.ErrorCode.ToSafeInt(), Desc = response.ErrorMessage, Values = new List<object> { response.CausedBy } }
                    };

                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ErrorCode);
                    result = Result.Set(message, response, errors);
                }

                var responseHeaders = new Dictionary<string, string>()
                {
                    { MediatorConst.FromCache,  "false" }
                };
                HeadersHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);
                dispatcherMessage.SetExtraValue(MediatorConst.FromCache, "false");
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", result.ToSafeJson());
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
        }

        #region PrivateMethod

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var samatUsername = dispatcherMessage.ApiOptions[MediatorConst.SamatUsername];
            var samatPassword = dispatcherMessage.ApiOptions[MediatorConst.SamatPassword];

            var auth = $"{samatUsername}:{samatPassword}";
            var authorization = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, authorization },
                    { MediatorConst.Accept,MediatorConst.AcceptValue },
                    { MediatorConst.ContentType , MediatorConst.JsonContentType}
                };
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        private async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string nationalCode, Result result, TimeSpan expireTime, ILogger logger)
        {
            try
            {
                if (result?.ResultData == null)
                    return;

                logger.LogInformation($"NationalIdOrLegalId IS: {nationalCode}, DataIs: " + result.ToSafeJson());

                if (result.IsSuccess)
                {
                    var cacheObj = new EsbCacheItemModel
                    {
                        CacheKey = $"{MediatorConst.CacheKey}:{nationalCode}",
                        ExpireTime = expireTime,
                        RequestId = dispatcherMessage.RequestId,
                        EsbCacheItem = new EsbCacheItem
                        {
                            Response = result.ToSafeJson(),
                            CacheDateTime = DateTime.Now,
                            Content_Type = MediatorConst.JsonContentType,
                            StatusCode = HttpStatusCode.OK
                        }
                    };

                    await requestManager.SetRequestCache(cacheObj, dispatcherMessage);
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning("SetToCacheExc", ex);
            }
        }

        private static void SendQueueRequest(DispatcherMessage dispatcherMessage, object outputRequest)
        {
            var connectionName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ConnectionName);
            var queueUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.QueueUsername);
            var queuePassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.QueueUsername);
            var writeQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.WriteQueue);
            var readQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ReadQueue);

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: connectionName,
                    connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                    content: outputRequest,
                    writeQueue: writeQueue,
                    readQueue: readQueue,
                    isAsync: false,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    consumerListenerIsActive: true,
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                    username: queueUsername,
                    password: queuePassword
                    );
        }
        #endregion
    }
}