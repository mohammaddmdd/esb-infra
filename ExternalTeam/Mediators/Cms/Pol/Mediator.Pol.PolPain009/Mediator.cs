using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Pol.PolPain009.Helpers;
using Mediator.Pol.PolPain009.Models;
using Microsoft.Extensions.Logging;
using System.Net;

//ESBEX-3322
namespace Mediator.Pol.PolPain009
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                ValidateRequestHeaders(dispatcherMessage);

                var inputRequest = await dispatcherMessage.BodyBytes.ConvertToString().XmlDeserialize<InputRequest>();
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);

                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = MediatorConst.TextPlainContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                var useTimeDifference = bool.Parse(CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TimeDifference));
                logger.MediatorInFlowCatch(ex.Message, ex);
                (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError, new object[] { MediatorConst.GregorianTime, gregorianDateTime, MediatorConst.SolarTime, solarDateTime });
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useTimeDifference = bool.Parse(CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TimeDifference));
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("PolResponseIsEmpty!", (int)RsCodeType.InvalidServerResponse);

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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError, new object[] { MediatorConst.GregorianTime, gregorianDateTime, MediatorConst.SolarTime, solarDateTime });
            }
        }

        #region PrivateMethod

        private static (DateTime, DateTime) SetResponseTimeHeaders(DispatcherMessage dispatcherMessage, bool useTimeDifference)
        {
            var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>(MediatorConst.EntranceDateTime));
            DateTime responseGregorianDateTime;
            PersianDateTimeHelper responseSolarDateTime;

            if (useTimeDifference)
            {
                var gregorianDate = DateTime.Parse(dispatcherMessage.RequestHeaders.GetValue(MediatorConst.GregorianTime)?.FirstOrDefault());
                var solarDate = PersianDateTimeHelper.Parselong(string.Join("", dispatcherMessage.RequestHeaders.GetValue(MediatorConst.SolarTime)?.FirstOrDefault(s => s.Where(char.IsDigit).Count() == 14)?.Where(char.IsDigit)?.ToArray() ?? new char[0])?.PadRight(17, '0'));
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
                {MediatorConst.GregorianTime, gregorianDateTime.ToString(MediatorConst.DateTimeFormat) },
                {MediatorConst.SolarTime, solarDateTime.ToString(MediatorConst.DateTimeFormat)}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static void ValidateRequestHeaders(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.CreditorBic, out var creditorBic) || string.IsNullOrWhiteSpace(creditorBic?.FirstOrDefault()))
                throw new MediatorException(MediatorConst.CreditorBicMessage, (int)RsCodeType.WrongInputParameters);
            
            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.MessageId, out var messageId) || string.IsNullOrWhiteSpace(messageId?.FirstOrDefault()))
                throw new MediatorException(MediatorConst.MessageIdMessage, (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.DebtorBic, out var debtorBic) || string.IsNullOrWhiteSpace(debtorBic?.FirstOrDefault()))
                throw new MediatorException(MediatorConst.DebtorBicMessage, (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.MessageType, out var messageType) || string.IsNullOrWhiteSpace(messageType?.FirstOrDefault()))
                throw new MediatorException(MediatorConst.MessageTypeMessage, (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.GregorianTime, out var gregorian) || string.IsNullOrWhiteSpace(gregorian?.FirstOrDefault()))
                throw new MediatorException(MediatorConst.GregorianTimeMessage, (int)RsCodeType.WrongInputParameters);

            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.SolarTime, out var solar) || string.IsNullOrWhiteSpace(solar?.FirstOrDefault()))
                throw new MediatorException(MediatorConst.SolarTimeMessage, (int)RsCodeType.WrongInputParameters);
        }

        private static void SetSuccessResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            var result = Result.Create((int)RsCodeType.Ok, message.EnMessage);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
        }

        private static async Task SetUnSuccessResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var rsCode = (int)RsCodeType.ClientError;
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorInReceivedMessage);
            var result = Result.Create(rsCode, message.EnMessage);

            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
        }

        #endregion
    }
}
