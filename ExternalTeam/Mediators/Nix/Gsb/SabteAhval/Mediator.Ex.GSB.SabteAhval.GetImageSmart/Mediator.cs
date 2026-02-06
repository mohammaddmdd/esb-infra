using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Helpers;
using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models;
using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

//ESBEX-3225, 3327, 3380
namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var keyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialKey);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);

                var outputRequest = OutputRequest.Create(inputRequest, username, password, keyhanUserId, keyhanSerialKey);
                CalculateHeader(dispatcherMessage, bundleId, userKey);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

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
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(data.Fault?.FaultCode) || !string.IsNullOrWhiteSpace(data.Fault?.Faultstring))
                            {
                                logger.MediatorOutFlowData("ResponseFaultHasValue");
                                result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                            }
                            else
                            {
                                var returnResponse = data.GetImageSmartResponse?.Return;

                                if (returnResponse is null)
                                    result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                                else if (string.IsNullOrWhiteSpace(returnResponse.Message))
                                {
                                    if (string.IsNullOrWhiteSpace(returnResponse.Image))
                                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.TheRequestedInformationWasNotFound), traceId: traceId);
                                    else
                                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), returnResponse.Image, traceId: traceId);
                                }
                                else if (returnResponse.Message.Contains(MediatorConst.IsExcepted, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(returnResponse.Image))
                                {
                                    var exceptionObject = returnResponse.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();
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
                                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                            result = Result.Create(message, exceptionObject?.Exceptions ?? string.Empty, returnResponse.Image, traceId: traceId);
                                        }
                                        else
                                            result = Result.CreateUnSuccess(message, traceId: traceId);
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
                                        result = Result.Create(message, traceId: traceId);
                                    }
                                    else
                                        result = Result.CreateUnSuccess(message, traceId: traceId);
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.Message);
                                    result = Result.CreateUnSuccess(message, traceId: traceId);
                                }
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.CreateUnSuccess(message, traceId: traceId);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.CreateUnSuccess(message, traceId: traceId);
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

        #region PrivateMethods

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }
        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string bundleId, string userKey)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.BundleId, bundleId },
                { MediatorConst.UserKey, userKey},
                { MediatorConst.ContentType, MediatorConst.JsonContentType}
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }
        #endregion
    }
}
