using Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Shared;
using Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models;
using Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

//ESBEX-3494
namespace Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenValue);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("NixFidaTokenIsEmpty", (int)RsCodeType.UnknownError);

                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);

                CalculateHeader(dispatcherMessage, userKey, bundleId, token);

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("NixFidaResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ??
                    throw new MediatorException("NixFidaResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessStatusCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var responseResult = response.Result;
                        if (!responseResult.Data.AnyNotNull())
                            result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId);
                        else
                            result = Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), responseResult, traceId);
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
                    result = Result.CreateUnSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);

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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId, string token)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.UserKey, userKey },
                { MediatorConst.BundleIdKey, bundleId },
                { MediatorConst.Authorization, token },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}
