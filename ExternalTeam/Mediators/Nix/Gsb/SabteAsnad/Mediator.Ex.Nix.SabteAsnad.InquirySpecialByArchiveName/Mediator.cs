using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Helpers;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Shared;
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
using System.Text;
using System;

//ESBEX-3350
namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var username = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.GsbUserName);
                var password = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.GsbPassword);
                var userKey = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleId = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.BundleIdValue);
                var token = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.TokenValue);
                var x_Authorization = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.XAuthorizationValue);
                var athorization = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.AuthorizationValue);

                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                CalculateHeader(dispatcherMessage, userKey, bundleId, token, x_Authorization, athorization);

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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data?.InquiryResponse?.InquiryResult;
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
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethod

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId, string token, string xAuthorization, string authorization)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.UserKey, userKey},
                { MediatorConst.BundleIdKey, bundleId},
                { MediatorConst.TokenKey, token},
                { MediatorConst.XAuthorizationKey, xAuthorization},
                { MediatorConst.AuthorizationKey, authorization},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
