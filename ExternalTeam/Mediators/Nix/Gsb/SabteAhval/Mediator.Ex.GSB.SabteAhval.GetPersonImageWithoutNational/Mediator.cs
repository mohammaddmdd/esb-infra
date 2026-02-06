using Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Helpers;
using Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Shared;
using Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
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
using System.Linq;
using System;

//ESBEX-3226, 3327, 3380
namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational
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

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (response.Result?.Status is null)
                    result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                else
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;

                        if (data is null)
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                        else
                        {
                            var returnResponse = data.GetImageResponse?.Return;
                            if (returnResponse == null)
                                result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                            else
                            {
                                if ((returnResponse.MessageList == null || !returnResponse.MessageList.Any()) && (returnResponse.ErrorMessageList == null || !returnResponse.ErrorMessageList.Any()) && data.Fault is null)
                                {
                                    var rscode = !string.IsNullOrWhiteSpace(returnResponse.Image) ? (int)RsCodeType.SuccessResult : (int)RsCodeType.ImageDoesNotExist;
                                    message = await requestManager.GetResultMessageByRsCode(rscode);
                                    result = rscode == (int)RsCodeType.SuccessResult ? Result.CreateSuccess(message, returnResponse.Image, traceId) : Result.CreateUnSuccess(message, traceId);
                                }
                                else
                                {
                                    if (returnResponse.MessageList.AnyNotNull())
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.MessageList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));
                                        result = Result.CreateUnSuccess(message, traceId);
                                    }
                                    else if (returnResponse.ErrorMessageList.AnyNotNull())
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.ErrorMessageList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));
                                        result = Result.CreateUnSuccess(message, traceId);
                                    }
                                    else if (returnResponse.ServiceStatus.AnyNotNull())
                                    {
                                        var serviceStatus = returnResponse.ServiceStatus.FirstOrDefault();
                                        if (!string.IsNullOrWhiteSpace(serviceStatus.Message))
                                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, serviceStatus.Message);
                                        else
                                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, serviceStatus.Status?.FirstOrDefault());

                                        if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                        {
                                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                            result = Result.CreateSuccess(message, returnResponse.Image, traceId);
                                        }
                                        else
                                            result = Result.CreateUnSuccess(message, traceId);
                                    }
                                    else
                                    {
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                        result = Result.CreateUnSuccess(message, traceId);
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

                        result = Result.CreateUnSuccess(message, traceId);
                    }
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
