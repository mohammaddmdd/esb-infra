using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Helpers;
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Shared;
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2856
namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                //  inputRequest.Validate();

                //var seri = Convert.FromBase64String(inputRequest.ShenasnameSeri).ConvertToString();
                //if (seri.Contains("الف"))
                //    inputRequest.ShenasnameSeri = Convert.ToBase64String(seri.Replace("الف", "ا").ConvertToBytes());

                var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
                var userName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicSabteAhvalUserName);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicSabteAhvalPassword);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicSabteAhvalkeyhanUserId);
                var keyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PublicSabteAhvalkeyhanSerialKey);

                var outputRequest = OutputRequest.Create(inputRequest, userName, password, keyhanUserId, keyhanSerialKey);

                CalculateHeader(dispatcherMessage, apiKeyValue, packageIdValue);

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
                    throw new MediatorException("SitaadResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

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
                            var returnResponse = data.GetImageResponse?.Return;

                            if (returnResponse == null)
                                result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

                            else
                            {
                                if ((returnResponse.MessageList == null || !returnResponse.MessageList.Any()) && (returnResponse.ErrorMessageList == null || !returnResponse.ErrorMessageList.Any()) && response.Result.Data?.Fault is null)
                                {
                                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                                    result = Result.Create(message, returnResponse.Image);
                                }
                                else
                                {
                                    if (returnResponse.MessageList != null && returnResponse.MessageList.Any())
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.MessageList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));
                                        result = Result.Create(message);
                                    }
                                    else if (returnResponse.ErrorMessageList != null && returnResponse.ErrorMessageList.Any())
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, returnResponse.ErrorMessageList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));
                                        result = Result.Create(message);
                                    }
                                    else
                                    {
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                                        result = Result.Create(message);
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

                        result = Result.Create(message);
                    }
                }
                else
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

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