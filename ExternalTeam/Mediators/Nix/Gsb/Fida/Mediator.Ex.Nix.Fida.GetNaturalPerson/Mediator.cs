using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Nix.Fida.GetNaturalPerson.Helpers;
using Mediator.Ex.Nix.Fida.GetNaturalPerson.Shared;
using Mediator.Ex.Nix.Fida.GetNaturalPerson.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

//ESBEX-3493
namespace Mediator.Ex.Nix.Fida.GetNaturalPerson
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("NixFidaTokenIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);
                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                CalculateHeader(dispatcherMessage, userKey, bundleId, token);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                var traceId = string.Empty;
                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                var innerStatus = response.Result?.Status;
                if (innerStatus != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    if (successCodes.Contains(innerStatus.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.CreateUnsuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);
                        else if (data.ServiceStatuses.AnyNotNull())
                        {
                            if (!string.IsNullOrWhiteSpace(data.ServiceStatuses?.FirstOrDefault()?.Message))
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ServiceStatuses?.FirstOrDefault()?.Message);
                            else
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, data.ServiceStatuses?.FirstOrDefault()?.Status.FirstOrDefault());

                            if (IsSuccessResult(dispatcherMessage, message.RsCode))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, data, traceId);
                            }
                            else
                                result = Result.CreateUnsuccess(message, data, traceId);
                        }
                        else
                            result = Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), data, traceId);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, innerStatus.StatusCode?.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(innerStatus.Message))
                            message.FaMessage = innerStatus.Message;

                        result = Result.CreateUnsuccess(message, traceId: traceId);
                    }
                }
                else
                    result = Result.CreateUnsuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse), traceId: traceId);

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

        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string userKey, string bundleId, string token)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.UserKey, userKey},
                { MediatorConst.BundleIdKey, bundleId},
                { MediatorConst.Authorization, token},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        #endregion
    }
}
