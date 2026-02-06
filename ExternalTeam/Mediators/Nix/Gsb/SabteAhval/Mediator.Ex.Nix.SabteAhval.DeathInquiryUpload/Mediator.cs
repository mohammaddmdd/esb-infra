using Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload.Helpers;
using Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload.Shared;
using Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;


//ESBEX-3309, 3380, 3405, 
namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryUpload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var userKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var deathUserName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DeathUserName);
                var deathPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.DeathPassword);

                var outputRequest = OutputRequest.Create(inputRequest, deathUserName, deathPassword);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CalculateHeader(dispatcherMessage, userKeyValue, bundleIdValue);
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
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;

                        if (data?.UploadResponse is null && data.Fault is null)
                        {
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), traceId);
                        }
                        else if (!string.IsNullOrWhiteSpace(data.UploadResponse?.Result))
                        {
                            logger.MediatorOutFlowData("UploadResponseResultIsNotNull");
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.UploadResponse.Result);
                            
                            if (message.RsCode == (int)RsCodeType.SuccessResult || IsSuccessResult(dispatcherMessage, message.RsCode))
                            {
                                message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.Create(message, traceId);
                            }
                            else
                                result = Result.Create(message, traceId);
                        }
                        else if (data.Fault != null)
                        {
                            logger.MediatorOutFlowData("UploadResponseFaultNotNull");
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                        }
                        else
                        {
                            if (data.UploadResponse.ServiceStatus.AnyNotNull())
                            {
                                if (!string.IsNullOrWhiteSpace(data.UploadResponse.ServiceStatus.FirstOrDefault().Message))
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.UploadResponse.ServiceStatus.FirstOrDefault().Message);
                                else
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.UploadResponse.ServiceStatus.FirstOrDefault().Status?.FirstOrDefault());

                                if (message.RsCode == (int)RsCodeType.SuccessResult || IsSuccessResult(dispatcherMessage, message.RsCode))
                                {
                                    message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.Create(message, traceId);
                                }
                                else
                                    result = Result.Create(message, traceId);                                
                            }
                            else
                                result = Result.Create(await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.UploadResponse.Result), traceId);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.Create(message, traceId);
                    }
                }
                else
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);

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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKeyValue, string bundleIdValue)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.UserKey, userKeyValue },
                { MediatorConst.BundleId, bundleIdValue},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}