using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Helpers;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Shared;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Models;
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

//ESBEX-3351
namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbUserName);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbPassword);
                var userKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var authorizationValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AuthorizationValue);
                var xAuthorizationValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.X_AuthorizationValue);
                var token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenValue);

                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                CalculateHeader(dispatcherMessage, userKeyValue, bundleIdValue, authorizationValue, xAuthorizationValue, token);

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
                    throw new MediatorException("NixResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("NixResponseIsNull", (int)RsCodeType.InvalidServerResponse);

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
                        var data = response.Result.Data?.InquirySpecialByNameResponse?.InquirySpecialByNameResult;
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                        else if (data.Successful.ToSafeBool())
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            result = Result.Create(message, data, traceId);
                        }
                        else if (data.ServiceStatus.AnyNotNull())
                        {
                            if (!string.IsNullOrWhiteSpace(data.ServiceStatus.FirstOrDefault().Message))
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ServiceStatus.FirstOrDefault().Message);
                            else
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ServiceStatus.FirstOrDefault().Status.FirstOrDefault());

                            if (IsSuccessResult(dispatcherMessage, message.RsCode))
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                            result = Result.Create(message, data, traceId);
                        }
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);

                            if (!string.IsNullOrWhiteSpace(data.Message))
                                message.FaMessage = data.Message;

                            result = Result.Create(message, data, traceId: traceId);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.Create(message, traceId: traceId);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message, traceId: traceId);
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId, string authorizationValue, string xAuthorizationValue, string token)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.Token, token},
                { MediatorConst.UserKey, userKey },
                { MediatorConst.BundleIdKey, bundleId},
                { MediatorConst.AuthorizationKey, authorizationValue},
                { MediatorConst.X_AuthorizationKey, xAuthorizationValue},
                { MediatorConst.ContentType, MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}