using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Cms.InsertCreditTransactionRequest.Helpers;


namespace Mediator.Cms.InsertCreditTransactionRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var rsCode = SetIncomingRequestRsCode(model);
                if (rsCode.HasValue)
                {
                    var message = await requestManager.GetResultMessageByRsCode(rsCode.Value);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    return;
                }
                var mediatorOptions = dispatcherMessage.ApiOptions;
                await Validator.CheckInputIsPod(dispatcherMessage, model, logger);
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                    {"userName",mediatorOptions["CMSHttpUsername"] },
                    {"password", mediatorOptions["CMSHttpPassword"]},
                    {"serviceName","insertCreditTransactionRequest" },
                    {"amount", model.Amount.ToSafeString() },
                    {"trxRequestIfxType",model.TrxRequestIfxType.ToSafeString() },
                    {"terminalType",model.TerminalType.ToSafeString() },
                    {"terminalId",model.TerminalId },
                    {"bankId",model.BankId },
                    {"transactionDate",model.TransactionDate },
                    {"transactionTime",model.TransactionTime },
                    {"isReverse" ,model.IsReverse.ToString().ToLower() } ,
                    {"bankCode" ,dispatcherMessage.ApiOptions["InsertCreditTrxBankCode"]}
                };


                if (!string.IsNullOrEmpty(model.DestCardPAN))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("destIdentifier", model.DestCardPAN);

                if (!string.IsNullOrEmpty(model.CardPAN))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("cardPAN", model.CardPAN);

                if (!string.IsNullOrEmpty(model.FileNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("fileNumber", model.FileNumber);

                if (!string.IsNullOrEmpty(model.TransactionRefNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("transactionRefNumber", model.TransactionRefNumber);

                if (!string.IsNullOrEmpty(model.TransactionSequenceCounter))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("transactionSequenceCounter", model.TransactionSequenceCounter);

                if (!string.IsNullOrEmpty(model.MainTransactionCounter))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("origSeqCntr", model.MainTransactionCounter);

                if (!string.IsNullOrEmpty(model.MainTransactionDate))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("origOrigDate", model.MainTransactionDate);

                if (!string.IsNullOrEmpty(model.MainTransactionIssuerBank))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("origFwdBnk", model.MainTransactionIssuerBank);

                if (!string.IsNullOrEmpty(model.MainTransactionReceiverBank))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("origBnk", model.MainTransactionReceiverBank);

                if (!string.IsNullOrEmpty(model.MainTransactionType))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("origType", model.MainTransactionType);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private int? SetIncomingRequestRsCode(RequestModel model)
        {
            try
            {
                DateTime gregorianDate;

                try
                {
                    gregorianDate = PersianDateTimeHelper.ParseShort(model.TransactionDate);
                }
                catch (Exception)
                {
                    return 1038;
                }

                if (model.Amount < 0)
                    return 1685;

                var terminalId = model.TerminalId.ToSafeLong();
                if (terminalId > 9999999999 || terminalId < 1)
                    return 2112;

                else if (model.BankId.Length != 6)
                    return 2116;

                else if (!Regex.IsMatch(model.TransactionDate, @"\d{4}/\d{2}/\d{2}"))
                    return 1038;

                else if (gregorianDate > DateTime.Now.Date)
                    return 1984;

                var isTransferType = model.TrxRequestIfxType == 7 || model.TrxRequestIfxType == 8 || model.TrxRequestIfxType == 9;
                if (string.IsNullOrEmpty(model.DestCardPAN) && (isTransferType || model.TrxRequestIfxType == 14))
                    return 2115;

                else if (isTransferType && (model.CardPAN == model.DestCardPAN))
                    return 2123;
                // else if (model.TrxRequestIfxType >= 1 && model.TrxRequestIfxType <= 5 && !string.IsNullOrEmpty(model.DestCardPAN))
                //   return 2124;
                else if (!TimeSpan.TryParse(model.TransactionTime, out TimeSpan time) || (PersianDateTimeHelper.ParseShort(model.TransactionDate) == DateTime.Now.Date && time > DateTime.Now.TimeOfDay))
                    return 2118;

                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                ResponseModel responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = new ResultModel
                    {
                        RsCode = message.RsCode,
                        IsSuccess = true,
                        Message = responseModel.Message,
                        ResultData = new ResultData
                        {
                            CardAccountState = responseModel.CardAccountState,
                            OpenToBuy = responseModel.OpenToBuy,
                            TransactionRSCode = responseModel.TransactionRSCode,
                            TransactionSequenceCounter = responseModel.TransactionSequenceCounter,
                            Result = responseModel.CreditTransactionVOList?.CreditTransactionVO ?? null
                        }
                    }.ToJson();
                }
                else
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, responseModel.Message);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
