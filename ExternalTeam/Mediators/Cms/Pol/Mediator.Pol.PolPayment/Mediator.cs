using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Text;
using System.Security.Cryptography;

namespace Mediator.Pol.PolPayment
{
    public class Mediator : ISingleFlowMediator
    {
        private const string SYNTAX_ERROR = "syntax-error";
        private const string SEMANTIC_ERROR = "semantic-error";
        private const string NOTIFICATION = "notification";
        private const string PACS008 = "pacs.008";
        private const string PACS004 = "pacs.004";
        private const string PACS002 = "pacs.002";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
            try
            {
                dispatcherMessage.SetExtraValue("RequestEntranceDateTime", dispatcherMessage.RequestResponse.RequestDateTime);

                //if (!ValidateDateTimes(dispatcherMessage))
                //{
                //    // because no time header set
                //    logger.LogWarning("InvalidDateTimeHeaders");
                //    SetUnsuccessResponse(dispatcherMessage, false);
                //    return;
                //}
                if (!dispatcherMessage.RequestHeaders.TryGetValue("x-message-type", out var messageType) || string.IsNullOrWhiteSpace(messageType.FirstOrDefault()))
                    throw new MediatorException("InvalidRequestHeaders", 1038);

                switch (dispatcherMessage.RequestHeaders.GetValue("x-message-type")?.FirstOrDefault()?.ToLower())
                {
                    case SYNTAX_ERROR:
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Pol.PolSyntaxError", StringComparison.OrdinalIgnoreCase));
                        break;
                    case SEMANTIC_ERROR:
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Pol.PolSemanticError", StringComparison.OrdinalIgnoreCase));
                        break;
                    case NOTIFICATION:
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Pol.PolNotification", StringComparison.OrdinalIgnoreCase));
                        break;
                    case PACS008:
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Pol.PolPacs008", StringComparison.OrdinalIgnoreCase));
                        break;
                    case PACS004:
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Pol.PolPacs004", StringComparison.OrdinalIgnoreCase));
                        break;
                    case PACS002:
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Pol.PolPacs002", StringComparison.OrdinalIgnoreCase));
                        break;
                    default:
                        throw new MediatorException("Invalid MessageType", 1038);
                }
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                SetUnsuccessResponse(dispatcherMessage, useTimeDifference);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetUnsuccessResponse(dispatcherMessage, useTimeDifference);
            }
        }

        #region PrivateMethods

        private bool ValidateDateTimes(DispatcherMessage dispatcherMessage)
        {
            bool isValidGregorian = dispatcherMessage.RequestHeaders.TryGetValue("x-ip-date-time-gregorian", out var gregorian) &&
                !string.IsNullOrWhiteSpace(gregorian?.FirstOrDefault()) && gregorian.FirstOrDefault()?.Where(char.IsDigit).Count() == 14 && DateTime.TryParse(gregorian?.FirstOrDefault(), out _);
            bool isValidSolar = dispatcherMessage.RequestHeaders.TryGetValue("x-ip-date-time-solar", out var solar) &&
                !string.IsNullOrWhiteSpace(solar?.FirstOrDefault()) && PersianDateTimeHelper.TryParse(string.Join("", solar?.FirstOrDefault(s => s.Where(char.IsDigit).Count() == 14)?.Where(char.IsDigit)?.ToArray() ?? new char[0])?.PadRight(17, '0'), out _);
            return isValidGregorian && isValidSolar;
        }

        private void SetUnsuccessResponse(DispatcherMessage dispatcherMessage, bool useTimeDifference)
        {
            SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
            dispatcherMessage.EndPointResponse = new
            {
                StatusCode = 400,
                Message = "Invalid message type",
            }.ToJson();
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            dispatcherMessage.ContentType = "application/json";
        }

        private void SetResponseTimeHeaders(DispatcherMessage dispatcherMessage, bool useTimeDifference)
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
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
                { "x-ip-date-time-gregorian", new string[] { responseGregorianDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } },
                { "x-ip-date-time-solar", new string[] { responseSolarDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } }
            };
        }

        #endregion

    }
}
