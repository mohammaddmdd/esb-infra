using Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Helpers;
using Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Shared;
using Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

//ESBEX-3228, 3327, 3380
namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var userName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserName);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var keyhanSerialId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialId);

                var outputRequest = OutputRequest.Create(inputRequest, userName, password, keyhanUserId, keyhanSerialId);

                CalculateHeader(dispatcherMessage);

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
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessStatusCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;

                        if (data is null)
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                        else if (data.GetEstelamResponse?.Return != null && string.IsNullOrWhiteSpace(data.Fault?.FaultString) && string.IsNullOrWhiteSpace(data.Fault?.FaultCode))
                        {
                            if (data.GetEstelamResponse.Return.EstelamPersonInfo is null)
                            {
                                if (!string.IsNullOrWhiteSpace(data.GetEstelamResponse.Return.ServiceStatus?.FirstOrDefault()?.Message))
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.GetEstelamResponse.Return.ServiceStatus?.FirstOrDefault()?.Message);
                                else
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.GetEstelamResponse.Return.ServiceStatus?.FirstOrDefault()?.Status?.FirstOrDefault());

                                if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                {
                                    if (dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.ApiVersion, out var apiVersion) && !string.IsNullOrWhiteSpace(apiVersion?.FirstOrDefault()) && apiVersion.FirstOrDefault() == ((int)ApiVersionType.ConsiderServiceStatusMapping).ToSafeString())
                                       message= await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);

                                   else
                                        message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                                    result = Result.CreateSuccess(message, null, data.GetEstelamResponse.Return, traceId);
                                }
                                else
                                    result = Result.CreateUnSuccess(message, traceId);
                            }
                            else if (string.IsNullOrWhiteSpace(data.GetEstelamResponse.Return.EstelamPersonInfo.Message))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, null, data.GetEstelamResponse.Return, traceId);
                            }
                            else if (data.GetEstelamResponse.Return.EstelamPersonInfo.Message.Contains("EXCEPTED", StringComparison.OrdinalIgnoreCase))
                            {
                                var exceptionObject = data.GetEstelamResponse.Return.EstelamPersonInfo.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();

                                if (exceptionObject == null)
                                    result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.ThisPersonHasExcepted), traceId);
                                else
                                {
                                    var innerObject = exceptionObject?.Exceptions as JObject;
                                    var objectProperty = innerObject?.Properties().FirstOrDefault();

                                    if (objectProperty is null || string.IsNullOrWhiteSpace(objectProperty.Name))
                                    {
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                        result = Result.CreateUnSuccess(message, traceId: traceId);
                                    }
                                    else
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, objectProperty.Name, (int)RsCodeType.ExceptedTypeNotFound);

                                        if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                        {
                                            message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                            result = Result.CreateSuccess(message, exceptionObject?.Exceptions ?? string.Empty, data.GetEstelamResponse.Return, traceId: traceId);
                                        }
                                        else
                                            result = Result.CreateUnSuccess(message, traceId);
                                    }
                                }
                            }
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.GetEstelamResponse.Return.EstelamPersonInfo.Message);
                                var exceptionsObj = data.GetEstelamResponse.Return.EstelamPersonInfo.ExceptionMessage?.JsonDeserialize<ExceptionMessage>()?.Exceptions;

                                if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                {
                                    message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.CreateSuccess(message, exceptionsObj ?? string.Empty, data.GetEstelamResponse.Return);
                                }
                                else
                                    result = Result.CreateUnSuccess(message, traceId);
                            }
                        }
                        else
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.CreateUnSuccess(message, traceId);
                    }
                }
                else
                    result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);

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

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        public static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.UserKey, CommonHelper.GetConfig(dispatcherMessage,MediatorConst.UserKeyValue)},
                { MediatorConst.BundleIdKey, CommonHelper.GetConfig(dispatcherMessage,MediatorConst.BundleIdValue)}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion

    }
}
