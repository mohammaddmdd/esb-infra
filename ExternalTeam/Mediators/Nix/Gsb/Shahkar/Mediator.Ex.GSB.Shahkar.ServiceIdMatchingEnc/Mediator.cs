using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Shares;
using Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models;
using Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Helpers;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3155, ESBEX-3327, ESBEX-3380
namespace Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var publicKey = dispatcherMessage.ApiOptions[MediatorConst.PublicKey];

                var iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                var identificationNo = EncryptionHelper.Encrypt(inputRequest.IdentificationNo, iat, publicKey);
                var serviceNumber = EncryptionHelper.Encrypt(inputRequest.ServiceNumber, iat, publicKey);
                var providerCode = dispatcherMessage.ApiOptions[MediatorConst.ProviderCode];

                var outputRequest = OutputRequest.Create(inputRequest, DateTime.Now, identificationNo, serviceNumber, providerCode);
                CalculateHeaders(dispatcherMessage);

                dispatcherMessage.SetExtraValue(MediatorConst.RequestId, outputRequest.RequestId);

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
                Result result = null;
                var requestId = dispatcherMessage.GetExtraValue<string>(MediatorConst.RequestId);

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorOnServerOperation);
                    result = Result.CreateUnSuccess(message, requestId, message.RsCode, traceId);
                }

                var nullResponse = dispatcherMessage.ApiOptions[MediatorConst.NullResRsCode];

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                {
                    logger.MediatorOutFlowData("ShahkarResponseIsEmpty");
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), traceId);
                }

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                {
                    logger.MediatorOutFlowData("ShahkarResponseIsNull");
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), traceId);
                }
                else
                {
                    if ((response.Result?.Status) == null)
                    {
                        logger.MediatorOutFlowData("ResponseResultStatusIsNull");
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                        result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), traceId);
                    }
                    else
                    {
                        var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                        var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                        if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                        {
                            if (response.Result.Data != null)
                            {
                                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                result = Result.CreateSuccess(message, response.Result.Data, requestId, traceId);
                            }
                            else
                            {
                                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                                result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), traceId);
                            }
                        }
                        else if (response.Result.Data != null && response.Result.Data.ServiceStatus.AnyNotNull())
                        {
                            Message message;
                            var serviceStatus = response.Result.Data.ServiceStatus.FirstOrDefault();
                            var code = !string.IsNullOrWhiteSpace(serviceStatus.Message) ? serviceStatus.Message : serviceStatus.Status?.FirstOrDefault();
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, code);
                            message.EnMessage = serviceStatus.Message;

                            if (IsSuccessResult(dispatcherMessage, message.RsCode))
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                message.EnMessage = serviceStatus.Message;
                                result = Result.CreateSuccess(message, response.Result.Data, requestId, traceId);
                            }
                            else
                                result = Result.CreateUnSuccess(message, requestId, serviceStatus.Status.FirstOrDefault().ToSafeLong(), traceId);
                        }
                        else
                        {
                            var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                            message.EnMessage = response.Result.Status.Message;
                            result = Result.CreateUnSuccess(message, requestId, response.Result.Status.StatusCode, traceId);
                        }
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

        #region Private Method

        private static bool IsSuccessResult(DispatcherMessage dispatcherMessage, int rscode)
        {
            var successRscodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessRscodes).SplitString(",").Select(int.Parse).ToList();
            return successRscodes.Exists(x => x.Equals(rscode));
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.ClientId]}:{dispatcherMessage.ApiOptions[MediatorConst.ClientSecret]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.XAuthorizationKey, authBasic },
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.UserKey, dispatcherMessage.ApiOptions[MediatorConst.UserKeyValue]},
                { MediatorConst.BundleIdKey, dispatcherMessage.ApiOptions[MediatorConst.BundleIdValue]}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}