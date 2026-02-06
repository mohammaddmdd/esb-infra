using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels;

//ESBEX-2855
namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4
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
                var apiUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiUserName);
                var apiPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiPassword);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);

                var outputRequest = OutputRequest.Create(apiUsername, apiPassword, keyhanUserId, keyhanSerialKey, inputRequest);

                CalculateHeaders(dispatcherMessage, pid, apiKey);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                Message message;
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadSabteAhvalResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            dispatcherMessage.EndPointResponse = FailedResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse)).ToSafeJson();
                        else
                        {
                            var returnResponse = data.GetEstelam4Response?.Return;

                            if (returnResponse == null || data.Fault != null)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                dispatcherMessage.EndPointResponse = FailedResultModel.Set(message).ToSafeJson();
                            }
                            else
                            {
                                if (string.IsNullOrWhiteSpace(returnResponse.Message) && !string.IsNullOrWhiteSpace(returnResponse.NationalId) && returnResponse.NationalId.Length >= 8)
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    dispatcherMessage.EndPointResponse = SuccessResultModel.Set(message, response).ToSafeJson();
                                }
                                else
                                {
                                    if (returnResponse.Message.Equals(MediatorConst.IsExcepted, StringComparison.OrdinalIgnoreCase))
                                    {
                                        var exceptionObject = returnResponse.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();
                                        var innerObject = exceptionObject?.Exceptions as JObject;
                                        var objectProperty = innerObject?.Properties().ToList().FirstOrDefault();

                                        message = await requestManager.GetResultMessageByRsCode(CommonHelper.MapExceptionTypeToEsb(objectProperty?.Name));

                                        dispatcherMessage.EndPointResponse = SuccessResultModel.SetWithException(message, response, exceptionObject?.Exceptions ?? string.Empty).ToJson();
                                    }
                                    else
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.Message);
                                        dispatcherMessage.EndPointResponse = FailedResultModel.Set(message).ToSafeJson();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());

                        if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Result.Status.Message))
                            message.FaMessage = response.Result.Status.Message;

                        dispatcherMessage.EndPointResponse = FailedResultModel.Set(message).ToSafeJson();
                    }
                   // else
                      //  dispatcherMessage.EndPointResponse = FailedResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse)).ToSafeJson();
                }
                else
                    dispatcherMessage.EndPointResponse = FailedResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse)).ToSafeJson();

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string pid, string apiKey)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                    { MediatorConst.PackageId, pid},
                    { MediatorConst.ApiKey, apiKey},
                    { MediatorConst.ContentType, $"{MediatorConst.JsonContentType}"},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}