using Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Shared;
using Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

//ESBEX-3469
namespace Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2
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

                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                CalculateHeader(dispatcherMessage, userKey, bundleId);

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
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                        else if (data.Result.ServiceStatus.AnyNotNull())
                        {
                            var serviceStatus = data.Result.ServiceStatus.FirstOrDefault();
                            var code = !string.IsNullOrWhiteSpace(serviceStatus.Message) ? serviceStatus.Message : serviceStatus.Status?.FirstOrDefault();
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, code);

                            if (IsSuccessResult(dispatcherMessage, message.RsCode) && data.Company != null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, data, traceId);
                            }
                            else
                                result = Result.CreateUnSuccess(message, traceId, data);
                        }
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.Result?.Code);

                            if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(data.Result?.Message))
                                message.FaMessage = data.Result?.Message;

                            if (IsSuccessResult(dispatcherMessage, message.RsCode) && data.Company != null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, data, traceId);
                            }
                            else
                                result = Result.CreateUnSuccess(message, traceId, data);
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.UserKey, userKey},
                { MediatorConst.BundleIdKey, bundleId},
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
