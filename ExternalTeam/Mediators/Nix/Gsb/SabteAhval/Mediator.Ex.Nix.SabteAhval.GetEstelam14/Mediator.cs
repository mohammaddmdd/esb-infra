using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models;
using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

//ESBEX-3337
namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var userName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbUserName);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbPassword);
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
                    throw new MediatorException("GsbResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("GsbResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null || !string.IsNullOrWhiteSpace(data.Fault?.FaultString) || !string.IsNullOrWhiteSpace(data.Fault?.FaultCode))
                        {
                            result = Result.UnsuccessCreate(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                        }
                        else if (!string.IsNullOrWhiteSpace(data.Message))
                        {
                            if (data.Message.Contains("EXCEPTED", StringComparison.OrdinalIgnoreCase))
                            {
                                var exceptionObject = data.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();

                                if (exceptionObject == null)
                                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.ThisPersonHasExcepted), null, data.GetEstelamResponse?.Return, traceId);
                                else
                                {
                                    var innerObject = exceptionObject?.Exceptions as JObject;
                                    var objectProperty = innerObject?.Properties()?.FirstOrDefault();
                                    if (innerObject is null || string.IsNullOrWhiteSpace(objectProperty?.Name))
                                    {
                                        logger.MediatorOutFlowData("ResponseExceptedObjectIsNull.");
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                    }
                                    else
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, objectProperty.Name, (int)RsCodeType.ExceptedTypeNotFound);

                                    if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                    {
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                        result = Result.Create(message, exceptionObject.Exceptions ?? null, data.GetEstelamResponse?.Return, traceId);
                                    }
                                    else
                                        result = Result.UnsuccessCreate(message, traceId: traceId);
                                }
                            }
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.Message);

                                if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.Create(message, null, data.GetEstelamResponse?.Return, traceId);
                                }
                                else
                                    result = Result.UnsuccessCreate(message, traceId: traceId);
                            }
                        }
                        else
                        {
                            var returnData = data.GetEstelamResponse?.Return;
                            if (returnData is null)
                            {
                                logger.MediatorOutFlowData("ResponseReturnDataIsNull.");
                                result = Result.UnsuccessCreate(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                            }
                            else if (returnData.MessageList.AnyNotNull())
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnData.MessageList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));
                                result = Result.UnsuccessCreate(message, traceId: traceId);
                            }
                            else if (returnData.ErrorMessageList.AnyNotNull())
                            {
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnData.ErrorMessageList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));
                                result = Result.UnsuccessCreate(message, traceId: traceId);
                            }
                            else if (returnData.ServiceStatus.AnyNotNull())
                            {
                                if (!string.IsNullOrWhiteSpace(returnData.ServiceStatus.FirstOrDefault()?.Message))
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnData.ServiceStatus.FirstOrDefault()?.Message);
                                else
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnData.ServiceStatus.FirstOrDefault()?.Status.FirstOrDefault());

                                if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.Create(message, null, returnData, traceId: traceId);
                                }
                                else
                                    result = Result.UnsuccessCreate(message, traceId: traceId);
                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.Create(message, null, returnData, traceId: traceId);
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.UnsuccessCreate(message, traceId: traceId);
                    }
                }
                else
                    result = Result.UnsuccessCreate(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);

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