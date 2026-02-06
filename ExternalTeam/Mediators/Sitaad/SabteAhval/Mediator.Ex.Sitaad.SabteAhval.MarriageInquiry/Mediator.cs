using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models;
using Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Shared;
using Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Helpers;
using System.Net;

//ESBEX-3086
namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
            var apiKeyValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
            var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageIdValue);
            var userName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
            var keyhanUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUsername);
            var KeyhanSerial = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerial);

            var outputRequest = OutputRequest.Create(inputRequest, userName, password, keyhanUsername, KeyhanSerial);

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
                throw new MediatorException("SitaadSabteAhvalResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ??
                throw new MediatorException("SitaadResponseIsNull", (int)RsCodeType.InvalidServerResponse);

            Message message;
            Result result;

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
                        if (data.Payload is null)
                            throw new MediatorException("SitaadResponseStatusIsNull", (int)RsCodeType.InvalidServerResponse);
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Result.Data.Status);
                            result = Result.Create(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null);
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
