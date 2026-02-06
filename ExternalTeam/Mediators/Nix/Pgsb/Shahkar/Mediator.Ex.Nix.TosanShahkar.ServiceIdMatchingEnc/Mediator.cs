using System;
using System.Linq;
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
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Shares;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Helpers;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3238
//ESBEX-3327
namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc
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

                Message message;

                if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorOnServerOperation);
                    result = Result.CreateUnSuccess(message, requestId, message.RsCode, message.EnMessage, message.FaMessage);
                }

                var nullResponse = dispatcherMessage.ApiOptions[MediatorConst.NullResRsCode];
                var validResRsCode = dispatcherMessage.ApiOptions[MediatorConst.ValidResRsCode].SplitString(",").ToList();

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), message.EnMessage, message.FaMessage);
                }

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                {
                    //message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, nullResponse);
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
                    result = Result.CreateUnSuccess(message, requestId, nullResponse.ToSafeLong(), message.EnMessage, message.FaMessage);
                }

                if (response.Result?.Data != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status?.StatusCode.ToSafeString()) && validResRsCode.Contains(response.Result.Data.Response.ToString()))
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        result = Result.CreateSuccess(message, response.Result.Data, requestId);
                    }
                    else if (response.Result.Data != null && response.Result.Data.ServiceStatus.AnyNotNull())
                    {
                        var serviceStatus = response.Result.Data.ServiceStatus.FirstOrDefault();

                        if (!string.IsNullOrWhiteSpace(serviceStatus.Message))
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, serviceStatus.Message);
                        else
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, serviceStatus.Status?.FirstOrDefault());

                        result = Result.CreateUnSuccess(message, requestId, serviceStatus.Status?.FirstOrDefault().ToSafeLong(), serviceStatus.Message, message.FaMessage);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status?.StatusCode.ToSafeString());
                        result = Result.CreateUnSuccess(message, requestId, response.Result.Status?.StatusCode, response.Result.Status?.Message, message.FaMessage);
                    }
                }
                else
                {
                    //message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, nullResponse);
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NoAnswerWasFoundForTheRequested);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.Username]}:{dispatcherMessage.ApiOptions[MediatorConst.Password]}";
            var authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, authBasic },
                { MediatorConst.ExtUsername, dispatcherMessage.ApiOptions[MediatorConst.ExtUsernameValue]} ,
                { MediatorConst.ExtPassword, dispatcherMessage.ApiOptions[MediatorConst.ExtPasswordValue]}

            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}