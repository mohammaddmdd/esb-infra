using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Nix.Gomrok.WS95.Helpers;
using Mediator.Ex.Nix.Gomrok.WS95.Models;
using Mediator.Ex.Nix.Gomrok.WS95.Shared;
using Microsoft.Extensions.Logging;

//ESBEX-3532
namespace Mediator.Ex.Nix.Gomrok.WS95
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Token);
                CalculateHeader(dispatcherMessage, userKey, bundleId, token);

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
                throw;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("NixGomrokResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ??
                    throw new MediatorException("NixGomrokResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();
                var warning = response.Warnings;
                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId, warning: warning);
                        else
                        {
                            var innerData = data.InnerData;
                            if ((innerData.InquiryResponse.HasValue && innerData.InquiryResponse.GetValueOrDefault()) || data.ErrorCode is null || IsSuccessGomrokResult(dispatcherMessage, data.ErrorCode.GetValueOrDefault()))
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data, traceId, warning);
                            else
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider), data, traceId, warning);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        result = Result.Create(message, data: null, traceId, warning);
                    }
                }
                else
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), data: null, traceId: traceId, warning);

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


        #region PrivateMethod

        private static bool IsSuccessGomrokResult(DispatcherMessage dispatcherMessage, long errorCode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GomrokSuccessCodes).SplitString(",").Select(long.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(errorCode));
        }

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId, string token)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.BundleIdKey, bundleId},
                { MediatorConst.Authorization, token},
                { MediatorConst.UserKey, userKey},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
