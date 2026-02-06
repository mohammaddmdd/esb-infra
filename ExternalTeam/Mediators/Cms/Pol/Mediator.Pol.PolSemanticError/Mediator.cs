using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pol.PolSemanticError
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var document = await dispatcherMessage.BodyBytes.ConvertToString().XmlDeserialize<RequestModel>();

                document.ValidateRequest();

                var reqDic = new Dictionary<string, string>
                {
                    { "serviceName", "polTransactionSemanticErrorV2" },
                    { "userName", dispatcherMessage.ApiOptions["CMSHttpUsername"] },
                    { "password", dispatcherMessage.ApiOptions["CMSHttpPassword"] }
                };

                FillReqByHeaderValues(dispatcherMessage, reqDic);

                document.AddPropertiesAsDictionary(reqDic);

                dispatcherMessage.EndPointModel.QueryStrings = reqDic;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.IsSyncQueueRequest = Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]);
                dispatcherMessage.SetExtraValue("IsRejected", true);
                dispatcherMessage.SetExtraValue("IBan", document.FIToFIPmtStsRpt.TransactionInformationAndStatus.OriginalTransactionReference.DbtrAcct.Id.DebtorAccountIBAN);
                dispatcherMessage.SetExtraValue("Amount", document.FIToFIPmtStsRpt.TransactionInformationAndStatus.OriginalTransactionReference.InterBankSettlement.InterBankSettlementAmount);

            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                SetUnSuccessResponse(dispatcherMessage);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetUnSuccessResponse(dispatcherMessage);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]))
                    {
                        var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                        var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                        if (message.RsCode == 1 || message.RsCode == 18)
                        {
                            if (message.RsCode == 1)
                                dispatcherMessage.SetExtraValue("TransactionId", responseModel.TransactionId);
                            SetSuccessResponse(dispatcherMessage);
                        }
                        else
                            SetUnSuccessResponse(dispatcherMessage);
                    }
                    else
                        SetSuccessResponse(dispatcherMessage);
                }
                else
                    SetUnSuccessResponse(dispatcherMessage);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                SetUnSuccessResponse(dispatcherMessage);
            }
        }

        #region PrivateMethods

        private void SetSuccessResponse(DispatcherMessage dispatcherMessage)
        {
            SetResponseTimeHeaders(dispatcherMessage);

            dispatcherMessage.EndPointResponse = new
            {
                StatusCode = 200,
                Message = "Payment statement was received"
            }.ToJson();
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
        }

        private void SetUnSuccessResponse(DispatcherMessage dispatcherMessage)
        {
            SetResponseTimeHeaders(dispatcherMessage);

            dispatcherMessage.EndPointResponse = new
            {
                StatusCode = 400,
                Message = "Invalid message type"
            }.ToJson();

            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
        }

        private void SetResponseTimeHeaders(DispatcherMessage dispatcherMessage)
        {
            var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>("RequestEntranceDateTime"));
            DateTime responseGregorianDateTime;
            PersianDateTimeHelper responseSolarDateTime;

            if (bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]))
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
                { "x-ip-date-time-gregorian", new [] { responseGregorianDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } },
                { "x-ip-date-time-solar", new [] { responseSolarDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } }
            };
        }

        private void FillReqByHeaderValues(DispatcherMessage dispatcherMessage, Dictionary<string, string> reqDic)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-tx-id", out var txId) || string.IsNullOrWhiteSpace(txId?.FirstOrDefault()))
                throw new MediatorException("header x-tx-id null", 1038);

            reqDic.Add("transactionIdentification", txId.First());

            var headers = new Dictionary<string, string>
            {
                {"x-creditor-bic", "creditorBIC" },
                {"x-debtor-bic", "debtorBIC" },
                {"x-ip-date-time-gregorian" , "dateTimeGregorian" },
                {"x-ip-date-time-solar" , "dateTimeSolar" }
            };

            foreach (var header in headers)
                reqDic.Add(header.Value, CalculateHeader(dispatcherMessage, header.Key));
        }

        private string CalculateHeader(DispatcherMessage dispatcherMessage, string headerKey)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                return string.Empty;

            var headerValue = dispatcherMessage.RequestHeaders.GetValue(headerKey);
            if (headerValue == null || !headerValue.Any() || string.IsNullOrEmpty(headerValue[0]))
                return string.Empty;

            return headerValue[0];
        }

        #endregion

    }
}
