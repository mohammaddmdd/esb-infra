using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Pol.PolAcmt024.Helpers;
using Mediator.Pol.PolAcmt024.Shared;
using Mediator.Pol.PolAcmt024.Models;
using Microsoft.Extensions.Logging;
using System.Net;

//ESBEX-3259
namespace Mediator.Pol.PolAcmt024;

public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
        try
        {
            ValidateRequestHeaders(dispatcherMessage);
            var inputRequest = await dispatcherMessage.BodyBytes.ConvertToString().XmlDeserialize<InputRequest>();

            var username = CommonHelper.GetStaticOrApiOption(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetStaticOrApiOption(dispatcherMessage, MediatorConst.Password);

            var outputRequest = OutputRequest.Create(inputRequest, username, password);
            dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = MediatorConst.TextContentType;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch(ex.Message, ex);
            (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
        try
        {
            if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                throw new MediatorException("PolResponseEmpty!", (int)RsCodeType.InvalidServerResponse);

            var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>() ?? throw new MediatorException("PolResponseNull!", (int)RsCodeType.InvalidServerResponse);

            int rsCode;
            var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
            string enMessage;
            if (dispatcherMessage.IsSuccessStatusCode && message.RsCode == (int)RsCodeType.SuccessResult)
            {
                rsCode = (int)PolPayRsCodeType.Ok;
                enMessage = message.EnMessage;
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            else
            {
                rsCode = (int)PolPayRsCodeType.ClientError;
                enMessage = (await requestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorInReceivedMessage)).EnMessage;
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            }

            var result = Result.Create(rsCode, enMessage);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage,useTimeDifference);
            SetHeaders(dispatcherMessage, gregorianDateTime, solarDateTime);
            dispatcherMessage.ContentType = MediatorConst.ContentType;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch(ex.Message, ex);

            (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
            throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
        }
    }

    #region PRIVATE METHODS

    private static void ValidateRequestHeaders(DispatcherMessage dispatcherMessage)
    {
        if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.MessageTypeHeader, out var messageType) || string.IsNullOrWhiteSpace(messageType?.FirstOrDefault()))
            throw new MediatorException("x-message-type header is not set", 1038);

        if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.GregorianHeader, out var gregorian) || string.IsNullOrWhiteSpace(gregorian?.FirstOrDefault()))
            throw new MediatorException("x-ip-date-time-gregorian header is not set", 1038);

        if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.SolarHeader, out var solar) || string.IsNullOrWhiteSpace(solar?.FirstOrDefault()))
            throw new MediatorException("x-ip-date-time-solar header is not set", 1038);
    }

    private static void SetHeaders(DispatcherMessage dispatcherMessage, DateTime gregorianDateTime,DateTime solarDateTime)
    {
        var headersKeyValues = new Dictionary<string, string>
        {
            {MediatorConst.GregorianDateTimeHeader,gregorianDateTime.ToString(MediatorConst.DateFormat) },
            {MediatorConst.SolarDateTimeHeader,solarDateTime.ToString(MediatorConst.DateFormat)}
        };

        HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
    }

    private static (DateTime, DateTime) SetResponseTimeHeaders(DispatcherMessage dispatcherMessage, bool useTimeDifference)
    {
        var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>("RequestEntranceDateTime"));
        DateTime responseGregorianDateTime;
        PersianDateTimeHelper responseSolarDateTime;

        if (useTimeDifference)
        {
            var gregorianDate = DateTime.Parse(dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-gregorian")?.FirstOrDefault());
            var solarDate = PersianDateTimeHelper.Parselong(string.Join("", dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-solar")?.FirstOrDefault(s => s.Where(char.IsDigit).Count() == 14)?.Where(char.IsDigit)?.ToArray() ?? new char[0])?.PadRight(17, '0'));
            responseGregorianDateTime = gregorianDate.Add(timeDifference);
            responseSolarDateTime = solarDate.Add(timeDifference);
        }
        else
        {
            responseGregorianDateTime = DateTime.Now;
            responseSolarDateTime = new PersianDateTimeHelper(responseGregorianDateTime);
        }
        return (responseGregorianDateTime, responseSolarDateTime);
    }
    #endregion
}