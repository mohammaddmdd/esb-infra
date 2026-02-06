using Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Helpers;
using Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Shared;
using Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models;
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

//ESBEX-3310, ESBEX-3380
namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserName);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);

                var outputRequest = OutputRequest.Create(username, password);
                CalculateHeader(dispatcherMessage, bundleId, userKey);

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
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                        else
                        {
                            var returnResponse = data.DownloadResponse?.DownloadResult;

                            if (returnResponse is null)
                            {
                                logger.MediatorOutFlowData("DownloadResponseIsNull");
                                result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                            }
                            else if (data.Fault != null)
                            {
                                logger.MediatorOutFlowData("DownloadResponseFaultNotNull");
                                result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                            }
                            else
                            {
                                if (string.IsNullOrWhiteSpace(returnResponse.ErrorMessage))
                                {
                                    if (string.IsNullOrWhiteSpace(returnResponse.Data))
                                        result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.TheRequestedInformationWasNotFound), traceId);
                                    else
                                        result = Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), traceId, returnResponse);
                                }
                                else if (returnResponse.ServiceStatus.AnyNotNull())
                                {
                                    var serviceStatus = returnResponse.ServiceStatus.FirstOrDefault();

                                    if (!string.IsNullOrWhiteSpace(serviceStatus.Message))
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, serviceStatus.Message);
                                    else
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, serviceStatus.Status?.FirstOrDefault());

                                    if (message.RsCode == (int)RsCodeType.SuccessResult || IsSuccessResult(dispatcherMessage, message.RsCode))
                                    {
                                        message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                        result = Result.CreateSuccess(message, traceId);
                                    }
                                    else
                                        result = Result.CreateUnSuccess(message, traceId);
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.ErrorMessage);

                                    if (message.RsCode == (int)RsCodeType.SuccessResult || IsSuccessResult(dispatcherMessage, message.RsCode))
                                    {
                                        message = message.RsCode == (int)RsCodeType.SuccessResult ? message : await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                        result = Result.CreateSuccess(message, traceId);
                                    }
                                    else
                                        result = Result.CreateUnSuccess(message, traceId);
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

        #region PrivateMethods

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string bunldeId, string userKey)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.UserKey,userKey },
                { MediatorConst.BundleIdKey,bunldeId},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}
