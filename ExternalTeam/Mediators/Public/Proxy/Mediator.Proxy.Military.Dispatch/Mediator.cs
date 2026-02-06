using Mediator.Proxy.Military.Dispatch.Helpers;
using Mediator.Proxy.Military.Dispatch.Models;
using Mediator.Proxy.Military.Dispatch.Shared;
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
using StackExchange.Redis;
using System.DirectoryServices;
using System.Net;

//ESBEX-3318 - 4186
namespace Mediator.Proxy.Military.Dispatch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var bankName = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.BankName);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.AfraAddress, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.DgtAddress, StringComparison.OrdinalIgnoreCase)
                   )
                {
                    if (bankName.Contains("Pasargad", StringComparison.OrdinalIgnoreCase))
                    {
                        string newPath = MediatorConst.DgtAddress;

                        var uriBuilder = new UriBuilder(dispatcherMessage.EndPointModel.EndPointUri)
                        {
                            Path = newPath.TrimStart('/')
                        };
                        dispatcherMessage.EndPointModel.EndPointUri = uriBuilder.ToString();
                        dispatcherMessage.EndPointModel.MethodName = newPath;
                        logger.LogInformation($"endPointUri is:{uriBuilder.ToString()}");
                    }

                    var useCache = false;
                    useCache = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    inputRequest.Validate();
                    var redisKey = $@"{MediatorConst.CacheKey}:{inputRequest.Payload.NationalId}";
                    var cacheResult = await requestManager.GetCachedRequest(redisKey, true);
                    if (!string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        dispatcherMessage.EndPointResponse = cacheResult.Response;
                        logger.LogInformation($"SetResultfromCache - CacheKey Is --> {MediatorConst.CacheKey}:{inputRequest.Payload.NationalId} - Response Is --> {cacheResult?.Response}");
                        dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>()
                        {
                            { MediatorConst.FromCache , new string [] {MediatorConst.True } } 
                        };
                        return;
                    }

                    var outputRequest = OutputRequest.Create(inputRequest);
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.SetExtraValue("MilitaryInputRequest", inputRequest.ToSafeJson());
                    logger.LogInformation("Start SelfCall");
                }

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
                    throw new MediatorException("ProxyResponseIsEmpty", (int)RsCodeType.UnknownError);

                Message message;
                SuccessResult successResult;

                #region IsNotPod
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.AfraAddress, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ProxyResponseIsnull", (int)RsCodeType.UnknownError);

                    if (response.RsCode == (int)RsCodeType.SuccessResult)
                    {
                        var payloadClass = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.SuccessPayloadClass) ?? MediatorConst.SuccessPayloadValue;
                        var type = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.SuccessType) ?? MilitaryType.Ordinary;
                        var resultMapping = new Dictionary<string, string>
                        {
                            { "1", "ALLOWED" },
                            { "0", "NOT_ALLOWED" },
                            { "-1", "NOT_FOUND" }
                        };
                        if (response.ResultData?.Result is null)
                            throw new MediatorException("ResultDataFromAfraIsNull", (int)RsCodeType.UnknownError);
                        if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.SetExpiration, out var setExpiration) && !string.IsNullOrWhiteSpace(setExpiration))
                            successResult = SuccessResult.Create(response.ResultData, type, payloadClass, resultMapping, setExpiration);
                        else
                            successResult = SuccessResult.Create(response.ResultData, type, payloadClass, resultMapping, null);

                        var useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache];
                        if(!string.IsNullOrWhiteSpace(useCache) && useCache.ToSafeBool())
                        {
                            var inputRequest = dispatcherMessage.GetExtraValue<string>("MilitaryInputRequest")?.JsonDeserialize<InputRequest>();
                            TimeSpan expireTimespan = new TimeSpan();
                            var expireTime = CommonHelpers.GetStaticOrApiOption(dispatcherMessage,MediatorConst.ExpireTime).ToSafeInt();
                            if (expireTime > 0)
                                expireTimespan = TimeSpan.FromMilliseconds(expireTime);
                            await SetResponseInCache( dispatcherMessage, requestManager, inputRequest.Payload.NationalId, successResult, expireTimespan, logger);
                        }
                        
                        dispatcherMessage.EndPointResponse = successResult.ToSafeJson();

                    }
                    else if (response.RsCode == (int)RsCodeType.WrongInputParameters || response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        string exceptionCode;
                        string exceptionMessage;
                        var payloadClass = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ExceptionPayloadClass) ?? MediatorConst.ExceptionPayloadValue;
                        var type = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ExceptionType) ?? MilitaryType.Exception;

                        if (response.RsCode == (int)RsCodeType.WrongInputParameters && response.ErrorList != null && response.ErrorList.Any() && response.ErrorList.FirstOrDefault()?.ParamName == MediatorConst.NationalCode)
                        {
                            exceptionCode = MediatorConst.InvalidInputExceptionCode;

                            var inputRequest = dispatcherMessage.GetExtraValue<string>("MilitaryInputRequest")?.JsonDeserialize<InputRequest>();
                            exceptionMessage = $"National ID '{inputRequest?.Payload?.NationalId}' is invalid";
                        }
                        else
                        {
                            exceptionCode = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ConfigExceptionCode) ?? MediatorConst.ExceptionCodeValue;

                            exceptionMessage = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ConfigExceptionMessage) ?? MediatorConst.ExceptionMessageValue;
                        }

                        var result = ExceptionResult.Create(MilitaryType.Exception, payloadClass, exceptionCode, exceptionMessage);

                        dispatcherMessage.EndPointResponse = result.ToSafeJson();

                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                        var result = EsbResult.Create(message);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                }

                #endregion

                #region IsPod
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.DgtAddress, StringComparison.OrdinalIgnoreCase))
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<DgtResponse>() ?? throw new MediatorException("ResponseFromDGT-ProxyResponseIsnull", (int)RsCodeType.UnknownError);

                    if (response.RsCode == (int)RsCodeType.SuccessResult)
                    {
                        var payloadClass = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.SuccessPayloadClass) ?? MediatorConst.SuccessPayloadValue;
                        var type = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.SuccessType) ?? MilitaryType.Ordinary;
                        var resultMapping = new Dictionary<string, string>
                        {
                            { "1", "ALLOWED" },
                            { "0", "NOT_ALLOWED" },
                            { "-1", "NOT_FOUND" }
                        };
                        if (response.ResultData?.Result?.Result is null)
                            throw new MediatorException("ResultDataFromDGTIsnull", (int)RsCodeType.UnknownError);

                        dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.SetExpiration, out var setExpiration);
                        successResult = SuccessResult.CreateDgt(response.ResultData, type, payloadClass, resultMapping, setExpiration);
                        var useCache = dispatcherMessage.ApiOptions[MediatorConst.UseCache];
                        if (!string.IsNullOrWhiteSpace(useCache) && useCache.ToSafeBool())
                        {
                            var inputRequest = dispatcherMessage.GetExtraValue<string>("MilitaryInputRequest")?.JsonDeserialize<InputRequest>();
                            TimeSpan expireTimespan = new TimeSpan();
                            var expireTime = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ExpireTime).ToSafeInt();
                            if (expireTime > 0)
                                expireTimespan = TimeSpan.FromMilliseconds(expireTime);
                            await SetResponseInCache(dispatcherMessage, requestManager, inputRequest.Payload.NationalId, successResult, expireTimespan, logger);
                        }
                        dispatcherMessage.EndPointResponse = successResult.ToSafeJson();
                    }
                    else if (response.RsCode == (int)RsCodeType.WrongInputParameters || response.RsCode == (int)RsCodeType.InvalidServerResponse)
                    {
                        string exceptionCode;
                        string exceptionMessage;
                        var payloadClass = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ExceptionPayloadClass) ?? MediatorConst.ExceptionPayloadValue;
                        var type = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ExceptionType) ?? MilitaryType.Exception;

                        if (response.RsCode == (int)RsCodeType.WrongInputParameters && response.ErrorList != null && response.ErrorList.Any() && response.ErrorList.FirstOrDefault()?.ParamName == MediatorConst.NationalCode)
                        {
                            exceptionCode = MediatorConst.InvalidInputExceptionCode;

                            var inputRequest = dispatcherMessage.GetExtraValue<string>("MilitaryInputRequest")?.JsonDeserialize<InputRequest>();
                            exceptionMessage = $"National ID '{inputRequest?.Payload?.NationalId}' is invalid";
                        }
                        else
                        {
                            exceptionCode = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ConfigExceptionCode) ?? MediatorConst.ExceptionCodeValue;

                            exceptionMessage = CommonHelpers.GetStaticOrApiOption(dispatcherMessage, MediatorConst.ConfigExceptionMessage) ?? MediatorConst.ExceptionMessageValue;
                        }

                        var result = ExceptionResult.Create(MilitaryType.Exception, payloadClass, exceptionCode, exceptionMessage);

                        dispatcherMessage.EndPointResponse = result.ToSafeJson();

                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                        var result = EsbResult.Create(message);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                }
                #endregion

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
        private async Task SetResponseInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string nationalCode, SuccessResult result, TimeSpan expireTime, ILogger logger)
        {
            try
            {
                if (result == null)
                    return;

                logger.LogInformation($"Success Result Is: {result}");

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
            catch (Exception ex)
            {
                logger.LogWarning("SetToCacheExc", ex);
            }
        }

        #endregion

    }
}
