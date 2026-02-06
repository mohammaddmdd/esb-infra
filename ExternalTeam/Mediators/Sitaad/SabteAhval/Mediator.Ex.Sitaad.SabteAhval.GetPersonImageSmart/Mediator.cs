using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels;
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Helpers;
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models;
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Shared;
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
using Newtonsoft.Json.Linq;
using System.Linq;
using System;

//ESBEX-2869
namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var keyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialKey);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var pid = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var outputRequest = OutputRequest.Create(inputRequest, username, password, keyhanUserId, keyhanSerialKey);
                CalculateHeader(dispatcherMessage, apiKey, pid);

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
                    throw new MediatorException("SitaadEndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.Result?.Status != null)
                {
                    var configSuccessCodes = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessCodes);
                    var successCodes = !string.IsNullOrWhiteSpace(configSuccessCodes) ? configSuccessCodes.SplitString(",") : new string[] { "200", "201" };

                    if (successCodes.Contains(response.Result.Status.StatusCode.ToSafeString()))
                    {
                        var data = response.Result.Data;
                        if (data is null)
                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(data.Fault?.FaultCode) || !string.IsNullOrWhiteSpace(data.Fault?.Faultstring))
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));
                            else
                            {
                                var returnResponse = data.GetImageSmartResponse?.Return;
                                if (returnResponse is null)
                                {
                                    var xmlResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<XmlResponse>();
                                    var xmlreturnResponse = xmlResponse.Result.Data?.Envelope?.Body?.XmlGetImageSmartResponse?.Return;
                                    if (xmlreturnResponse != null)
                                    {
                                        if (!string.IsNullOrWhiteSpace(xmlreturnResponse.Image))
                                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), xmlreturnResponse.Image);
                                        else
                                            result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.TheRequestedInformationWasNotFound));
                                    }
                                    else
                                        throw new MediatorException("SitaadSabteAhvalResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                                }
                                else if (string.IsNullOrWhiteSpace(returnResponse.Message))
                                {
                                    if (string.IsNullOrWhiteSpace(returnResponse.Image))
                                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.TheRequestedInformationWasNotFound));
                                    else
                                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), returnResponse.Image);
                                }
                                else if (returnResponse.Message.Equals(MediatorConst.IsExcepted, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(returnResponse.Image))
                                {
                                    var exceptionObject = returnResponse.ExceptionMessage?.JsonDeserialize<ExceptionMessage>();
                                    var innerObject = exceptionObject?.Exceptions as JObject;
                                    var objectProperty = innerObject?.Properties().FirstOrDefault();

                                    if (objectProperty is null || string.IsNullOrWhiteSpace(objectProperty.Name))
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                    else
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, objectProperty.Name);

                                    result = Result.Create(message, exceptionObject?.Exceptions ?? string.Empty, returnResponse.Image);
                                }
                                else
                                {
                                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.Message);
                                    result = Result.Create(message);
                                }
                            }
                        }
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Status.StatusCode.ToSafeString());
                        result = Result.Create(message);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    if (!string.IsNullOrWhiteSpace(response.Status?.Message))
                        message.FaMessage = response.Status.Message;

                    result = Result.Create(message);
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

        #region PrivateMethods
        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey, string pid)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey,apiKey },
                { MediatorConst.PackageId,pid},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}