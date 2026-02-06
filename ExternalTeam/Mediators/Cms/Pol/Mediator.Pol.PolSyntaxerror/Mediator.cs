using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pol.PolSyntaxError
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (IsBadRequest(dispatcherMessage))
                    throw new MediatorException("InvalidRequestModel", 1038);

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                    {"serviceName", "polTransactionSyntaxError" },
                    {"userName",  dispatcherMessage.ApiOptions["CMSHttpUsername"]},
                    {"password", dispatcherMessage.ApiOptions["CMSHttpPassword"]},
                    {"transactionIdentification", dispatcherMessage.RequestHeaders.GetValue("x-tx-id").FirstOrDefault() },
                    {"creditorBIC", dispatcherMessage.RequestHeaders.GetValue("x-creditor-bic")?.FirstOrDefault() ?? string.Empty },
                    {"debtorBIC", dispatcherMessage.RequestHeaders.GetValue("x-debtor-bic")?.FirstOrDefault() ?? string.Empty },
                    {"dateTimeGregorian", dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-gregorian")?.FirstOrDefault() ?? string.Empty },
                    {"dateTimeSolar", dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-solar")?.FirstOrDefault() ?? string.Empty },
                    //{"messageStatus", requestModel.MsgSts },
                    //{"errorMessage", requestModel.ErrorMsg },
                    //{"originalMessage", string.Empty }
                    {"messageStatus", requestModel.MessageStatus },
                    {"rejectCode", requestModel.RejectCode },
                    {"originalMessage", string.Empty },
                    {"rejectDescription", requestModel.RejectDescription },
                    {"originalMessageType", requestModel.OriginalMessageType },
                    {"traceIdentification", requestModel.TraceId }
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.IsSyncQueueRequest = Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                SetResponse(dispatcherMessage, useTimeDifference, false);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetResponse(dispatcherMessage, useTimeDifference, false);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]))
                    {
                        var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                        var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                        if (message.RsCode == 1 || message.RsCode == 18)
                            SetResponse(dispatcherMessage, useTimeDifference, true);
                        else
                            SetResponse(dispatcherMessage, useTimeDifference, false);
                    }
                    else
                        SetResponse(dispatcherMessage, useTimeDifference, true);
                }
                else
                    SetResponse(dispatcherMessage, useTimeDifference, false);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                SetResponse(dispatcherMessage, useTimeDifference, false);
            }
        }

        #region PrivateMethods

        private bool IsBadRequest(DispatcherMessage dispatcherMessage)
        {
            return !dispatcherMessage.RequestHeaders.TryGetValue("x-tx-id", out var txId) || string.IsNullOrWhiteSpace(txId?.FirstOrDefault());
            // ||
            //!dispatcherMessage.RequestHeaders.TryGetValue("x-creditor-bic", out var creditorBic) || string.IsNullOrWhiteSpace(creditorBic?.FirstOrDefault()) ||
            //!dispatcherMessage.RequestHeaders.TryGetValue("x-debtor-bic", out var debtorBic) || string.IsNullOrWhiteSpace(debtorBic?.FirstOrDefault());
        }

        private void SetResponse(DispatcherMessage dispatcherMessage, bool useTimeDifference, bool isSuccess)
        {
            SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
            if (isSuccess)
            {
                dispatcherMessage.EndPointResponse = new
                {
                    StatusCode = 200,
                    Message = "Payment statement was received",
                }.ToJson();
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            }
            else
            {
                dispatcherMessage.EndPointResponse = new
                {
                    StatusCode = 400,
                    Message = "Invalid message type",
                }.ToJson();
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
        }

        private void SetResponseTimeHeaders(DispatcherMessage dispatcherMessage, bool useTimeDifference)
        {
            var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>("RequestEntranceDateTime"));
            DateTime responseGregorianDateTime;
            PersianDateTimeHelper responseSolarDateTime;

            if (useTimeDifference)
            {
                DateTime gregorianDate = DateTime.Parse(dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-gregorian")?.FirstOrDefault());
                PersianDateTimeHelper solarDate = PersianDateTimeHelper.Parselong(string.Join("", dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-solar")?.FirstOrDefault(s => s.Where(char.IsDigit).Count() == 14)?.Where(char.IsDigit)?.ToArray() ?? new char[0])?.PadRight(17, '0'));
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
