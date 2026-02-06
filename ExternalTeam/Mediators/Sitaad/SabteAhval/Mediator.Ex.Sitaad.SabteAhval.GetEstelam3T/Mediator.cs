using Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Helpers;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Linq;
using System;

//ESBEX-2876
namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var publicUserName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicUserName);
                var publicPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicPassword);
                var publicKeyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicKeyhanUserId);
                var publicKeyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicKeyhanSerialKey);

                var outputRequest = OutputRequest.Create(inputRequest, publicUserName, publicPassword, publicKeyhanUserId, publicKeyhanSerialKey);

                CalculateHeader(dispatcherMessage, apiKeyValue, packageIdValue);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                    throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;

                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), string.Empty);
                        else if (data.GetEstelamResponse?.Return != null && string.IsNullOrWhiteSpace(data.Fault?.FaultString) && string.IsNullOrWhiteSpace(data.Fault?.FaultCode))
                        {
                            if (data.GetEstelamResponse.Return.EstelamPersonInfo is null && data.GetEstelamResponse.Return.TrackingInfo != null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                                result = Result.Create(message, string.Empty, data.GetEstelamResponse.Return);
                            }
                            else if (data.GetEstelamResponse.Return.EstelamPersonInfo != null && string.IsNullOrWhiteSpace(data.GetEstelamResponse.Return.EstelamPersonInfo.Message))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.Create(message, string.Empty, data.GetEstelamResponse.Return);
                            }
                            else if (string.Equals(data.GetEstelamResponse.Return.EstelamPersonInfo?.Message, "IS.EXCEPTED", StringComparison.OrdinalIgnoreCase))
                            {
                                var exceptionObject = data.GetEstelamResponse.Return.EstelamPersonInfo.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();
                                var innerObject = exceptionObject?.Exceptions as JObject;
                                var objectProperty = innerObject?.Properties().FirstOrDefault();
                                message = await requestManager.GetResultMessageByRsCode(MapExceptionTypeToEsb(objectProperty?.Name));
                                result = Result.Create(message, exceptionObject?.Exceptions ?? string.Empty, data.GetEstelamResponse.Return);
                            }
                            else if (data.GetEstelamResponse.Return.EstelamPersonInfo is null && data.GetEstelamResponse.Return.TrackingInfo is null)
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.GetEstelamResponse.Return.ServiceStatus?.FirstOrDefault()?.Message);
                                result = Result.Create(message, string.Empty, data.GetEstelamResponse.Return);
                            }
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.GetEstelamResponse.Return.EstelamPersonInfo.Message);
                                var exceptions = string.IsNullOrWhiteSpace(data.GetEstelamResponse.Return.EstelamPersonInfo.Message) ? string.Empty : data.GetEstelamResponse.Return.EstelamPersonInfo.ExceptionMessage?.JsonDeserialize<ExceptionMessage>()?.Exceptions;
                                result = Result.Create(message, exceptions, data.GetEstelamResponse.Return);
                            }
                        }
                        else
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), string.Empty);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.Create(message, string.Empty);
                    }
                }
                else
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), string.Empty);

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

        #region Private Methods

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey, string pid)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey,apiKey },
                { MediatorConst.PackageId,pid},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        private static int MapExceptionTypeToEsb(string exceptionType)
        {
            return exceptionType.ToLower() switch
            {
                "martyr" => 2313,
                "suspended" or "marked" => 2312,
                "cancellation" => 1676,
                "issue" => 2314,
                _ => 1,
            };
        }

        #endregion

    }
}