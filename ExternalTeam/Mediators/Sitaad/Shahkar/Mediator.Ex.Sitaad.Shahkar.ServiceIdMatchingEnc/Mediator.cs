using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Shares;
using Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models;
using Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Helpers;
using System.Net;

//ESBEX-2560
namespace Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var sitaadToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(sitaadToken))
                    throw new MediatorException("SitaadShahkarTokenEmpty", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var publicKey = dispatcherMessage.ApiOptions[MediatorConst.PublicKey];

                var iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var requestTime = DateTime.Now;

                var identificationNo = EncryptionHelper.Encrypt(inputRequest.IdentificationNo, iat, publicKey);
                var serviceNumber = EncryptionHelper.Encrypt(inputRequest.ServiceNumber, iat, publicKey);
                var providerCode = dispatcherMessage.ApiOptions[MediatorConst.ProviderCode];

                var outputRequest = OutputRequest.Create(inputRequest, providerCode, requestTime, identificationNo, serviceNumber);
                CalculateHeaders(dispatcherMessage, sitaadToken);

                dispatcherMessage.SetExtraValue("RequestId", outputRequest.RequestId);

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
                var requestId = dispatcherMessage.GetExtraValue<string>("RequestId");

                if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var comment = await requestManager.GetResultMessageByRsCode(5168);
                    result = Result.CreateUnSuccess(comment, requestId, comment.RsCode, comment.EnMessage, comment.FaMessage);
                }

                var nullResponse = dispatcherMessage.ApiOptions[MediatorConst.NullResponse];

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), message.EnMessage, message.FaMessage);
                }

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), message.EnMessage, message.FaMessage);
                }

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };
                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        if (response.Result.Data != null)
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            result = Result.CreateSuccess(message, response.Result.Data, requestId);
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                            result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), message.EnMessage, message.FaMessage);
                        }
                    }
                    else
                    {
                        var comment = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        result = Result.CreateUnSuccess(comment, requestId, response.Result.Status.StatusCode, response.Result.Status.Message, comment.FaMessage);
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), message.EnMessage, message.FaMessage);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string sitaadToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Pid, dispatcherMessage.ApiOptions[MediatorConst.PidValue]},
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
                { MediatorConst.ExtUsername, dispatcherMessage.ApiOptions[MediatorConst.ExtUsernameValue] },
                { MediatorConst.ExtPassword, dispatcherMessage.ApiOptions[MediatorConst.ExtPasswordValue] },
                { MediatorConst.Authorization, sitaadToken },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}