using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Pol.PolPain007.Helpers;
using Mediator.Pol.PolPain007.Models;
using Mediator.Pol.PolPain007.Shared;
using Microsoft.Extensions.Logging;
using System.Net;

//ESBEX-3260, ESBEX-3430
namespace Mediator.Pol.PolPain007
{
    public class Meditor : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                ValidateRequestHeaders(dispatcherMessage);

                var inputRequest = await dispatcherMessage.BodyBytes.ConvertToString().XmlDeserialize<InputRequest>();

                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.CmsHttpUsername);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.CmsHttpPassword);

                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = MediatorConst.TextPlainContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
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
                    throw new MediatorException("ResponseIsEmpty!", (int)RsCodeType.InvalidServerResponse);

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull!", (int)RsCodeType.InvalidServerResponse);
                    var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                    if (message.RsCode == (int)RsCodeType.SuccessResult)
                        SetSuccessResponse(dispatcherMessage, message);
                    else
                        await SetUnSuccessResponse(dispatcherMessage, requestManager);
                }
                else
                    await SetUnSuccessResponse(dispatcherMessage, requestManager);

                //SetResponseTimeHeaders(dispatcherMessage);
                (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                SetHeaders(dispatcherMessage, gregorianDateTime, solarDateTime);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
            }
        }

        #region Private Methods

        private static void ValidateRequestHeaders(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-message-id", out var messageId) || string.IsNullOrWhiteSpace(messageId?.FirstOrDefault()))
                throw new MediatorException("x-message-id header is not set", (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-message-type", out var messageType) || string.IsNullOrWhiteSpace(messageType?.FirstOrDefault()))
                throw new MediatorException("x-message-type header is not set", (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-creditor-bic", out var creditorBic) || string.IsNullOrWhiteSpace(creditorBic?.FirstOrDefault()))
                throw new MediatorException("x-creditor-bic header is not set", (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-debtor-bic", out var debtorBic) || string.IsNullOrWhiteSpace(debtorBic?.FirstOrDefault()))
                throw new MediatorException("x-debtor-bic header is not set", (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-ip-date-time-gregorian", out var gregorian) || string.IsNullOrWhiteSpace(gregorian?.FirstOrDefault()))
                throw new MediatorException("x-ip-date-time-gregorian header is not set", (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-ip-date-time-solar", out var solar) || string.IsNullOrWhiteSpace(solar?.FirstOrDefault()))
                throw new MediatorException("x-ip-date-time-solar header is not set", (int)RsCodeType.WrongInputParameters);
        }

        private static void SetSuccessResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            var result = Result.Create((int)PolRsCodeType.Ok, message.EnMessage);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
        }

        private static async Task SetUnSuccessResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var rsCode = (int)PolRsCodeType.ClientError;
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorInReceivedMessage);
            var result = Result.Create(rsCode, message.EnMessage);

            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
        }

        //private static void SetResponseTimeHeaders(DispatcherMessage dispatcherMessage)
        //{
        //    var timeDifference = DateTime.Now.Subtract(dispatcherMessage.RequestResponse.RequestDateTime);
        //    DateTime responseGregorianDateTime;
        //    PersianDateTimeHelper responseSolarDateTime;

        //    if (CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PolUseTimeDifference).ToSafeBool())
        //    {
        //        var gregorianDate = DateTime.Parse(dispatcherMessage.RequestHeaders.GetValue(MediatorConst.Gregorian)?.FirstOrDefault(g => g.Where(char.IsDigit).Count() == 14));
        //        var solarDate = PersianDateTimeHelper.Parselong(string.Join(string.Empty, dispatcherMessage.RequestHeaders.GetValue(MediatorConst.Solar)?.FirstOrDefault(s => s.Where(char.IsDigit).Count() == 14)?.Where(char.IsDigit)?.ToArray() ?? Array.Empty<char>())?.PadRight(17, '0'));
        //        responseGregorianDateTime = gregorianDate.Add(timeDifference);
        //        responseSolarDateTime = solarDate.Add(timeDifference);
        //    }
        //    else
        //    {
        //        responseGregorianDateTime = DateTime.Now;
        //        responseSolarDateTime = new PersianDateTimeHelper(responseGregorianDateTime);
        //    }

        //    dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
        //    {
        //        { MediatorConst.Gregorian, new [] { responseGregorianDateTime.ToString(MediatorConst.DateTimeFormat) } },
        //        { MediatorConst.Solar, new [] { responseSolarDateTime.ToString(MediatorConst.DateTimeFormat) } }
        //    };
        //}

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

        private static void SetHeaders(DispatcherMessage dispatcherMessage, DateTime gregorianDateTime, DateTime solarDateTime)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Gregorian, gregorianDateTime.ToString(MediatorConst.DateTimeFormat) },
                {MediatorConst.Solar, solarDateTime.ToString(MediatorConst.DateTimeFormat)}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}
