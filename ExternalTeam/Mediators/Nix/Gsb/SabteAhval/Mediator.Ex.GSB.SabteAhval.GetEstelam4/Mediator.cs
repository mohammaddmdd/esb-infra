using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models;
using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models.SubModels;

//ESBEX-3227, 3380
namespace Mediator.Ex.GSB.SabteAhval.GetEstelam4
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var keyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialId);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var apiUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbUserName);
                var apiPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbPassword);
                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);

                var outputRequest = OutputRequest.Create(inputRequest, apiUsername, apiPassword, keyhanUserId, keyhanSerialKey);

                CalculateHeaders(dispatcherMessage, userKey, bundleId);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                Message message;
                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            dispatcherMessage.EndPointResponse = FailedResultModel.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId).ToSafeJson();
                        else
                        {
                            var returnResponse = data.GetEstelam4Response?.Return;

                            if (returnResponse == null)
                            {
                                logger.MediatorOutFlowData("GetEstelam4ResponseReturnIsNull");
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                            }
                            else if (data.Fault != null)
                            {
                                logger.MediatorOutFlowData("ResponseFaultHasValue.");
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                            }
                            else
                            {
                                if (string.IsNullOrWhiteSpace(returnResponse.Message) && !string.IsNullOrWhiteSpace(returnResponse.NationalId) && returnResponse.NationalId.Length >= 8)
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    dispatcherMessage.EndPointResponse = SuccessResultModel.Create(message, response, traceId).ToSafeJson();
                                }
                                else
                                {
                                    if (returnResponse.Message.Contains(MediatorConst.IsExcepted, StringComparison.OrdinalIgnoreCase))
                                    {
                                        var exceptionObject = returnResponse.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();
                                        var innerObject = exceptionObject?.Exceptions as JObject;
                                        var objectProperty = innerObject?.Properties().ToList().FirstOrDefault();

                                        //if (objectProperty is null || string.IsNullOrWhiteSpace(objectProperty.Name))
                                        //    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                        //else
                                        //    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, objectProperty.Name, (int)RsCodeType.ExceptedTypeNotFound);

                                        //dispatcherMessage.EndPointResponse = SuccessResultModel.SetWithException(message, response, exceptionObject?.Exceptions ?? string.Empty, traceId).ToJson();

                                        if (objectProperty is null || string.IsNullOrWhiteSpace(objectProperty.Name))
                                        {
                                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                            dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                                        }
                                        else
                                        {
                                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, objectProperty.Name, (int)RsCodeType.ExceptedTypeNotFound);

                                            if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                            {
                                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                                dispatcherMessage.EndPointResponse = SuccessResultModel.SetWithException(message, response, exceptionObject?.Exceptions ?? string.Empty, traceId).ToSafeJson();
                                            }
                                            else
                                                dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                                        }
                                    }
                                    else if (returnResponse.ServiceStatus.AnyNotNull())
                                    {
                                        if (!string.IsNullOrWhiteSpace(returnResponse.ServiceStatus.FirstOrDefault().Message))
                                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.ServiceStatus.FirstOrDefault().Message);
                                        else
                                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.ServiceStatus.FirstOrDefault().Status?.FirstOrDefault());

                                        if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                        {
                                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                            dispatcherMessage.EndPointResponse = SuccessResultModel.Create(message, response, traceId).ToSafeJson();
                                        }
                                        else
                                            dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                                    }
                                    else
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.Message);
                                        dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, traceId).ToSafeJson();
                    }
                }
                else
                    dispatcherMessage.EndPointResponse = FailedResultModel.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId).ToSafeJson();

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string userKey, string bundleId)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                    { MediatorConst.UserKey, userKey},
                    { MediatorConst.BundleIdKey, bundleId},
                    { MediatorConst.ContentType, MediatorConst.JsonContentType},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}