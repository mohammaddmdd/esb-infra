using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.PayaStatementInquiry.End.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.PayaStatementInquiry.End.Helpers;
using Mediator.Shaparak.PayaStatementInquiry.End.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Shaparak.PayaStatementInquiry.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>("MainViewDepositTransactionResponse");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.GetExtraValue<string>("GetDepositInfoByIbanResponse");

                var inputRequest = body.JsonDeserialize<InputRequest>();

                Result result;
                if (inputRequest.RsCode == 1)
                    result = SetSuccessResult(dispatcherMessage, inputRequest);
                else
                    result = await SetUnsuccessResult(requestManager, inputRequest.RsCode, inputRequest.Message);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Your operation failed due to the a problem", 0);
            }
        }

        #region PrivateMethods

        private Result SetSuccessResult(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var turnoverList = new List<Turnover>();

            if (inputRequest.ResultData != null && inputRequest.ResultData.Any())
            {
                var turnoverType = dispatcherMessage.GetExtraValue<string>("TurnoverType");
                var fromAmount = dispatcherMessage.GetExtraValue<string>("FromAmount");
                var toAmount = dispatcherMessage.GetExtraValue<string>("ToAmount");
                var articleDescription = dispatcherMessage.GetExtraValue<string>("ArticleDescription");
                var voucherDescription = dispatcherMessage.GetExtraValue<string>("VoucherDescription");

                foreach (var item in inputRequest.ResultData)
                {
                    var turnover = new Turnover();
                    if (!IsFilteredResponseByAmountHaveItem(turnover, turnoverType, item.DebtorAmount, item.CreditorAmount, item.TransactionAmount))
                        continue;

                    var transactionDate = CommonHelper.GetTotalMillisecondDateTime(item.Date, item.Time);

                    if (!IsValidAmount(fromAmount, toAmount, turnover.amount))
                        continue;

                    if (!IsFilteredResponseByDescriptionHaveItem(dispatcherMessage, articleDescription, voucherDescription, turnover, item.Description))
                        continue;

                    if (!IsFilteredResponseByTimeHaveItem(dispatcherMessage, item.Time, item.Date))
                        continue;

                    turnover.balance = item.Amount.ToSafeLong();
                    turnover.voucherId = item.EventTypeName;
                    turnover.voucherBranchCode = item.BranchCode;
                    turnover.voucherBranchName = "ESB";
                    turnover.voucherDate = transactionDate;

                    turnoverList.Add(turnover);
                }
            }
            Result result;
            if (turnoverList != null && turnoverList.Any())
                result = Result.Set(turnovers: turnoverList.OrderBy(x => x.voucherDate).ToList());
            else
                result = Result.Set(new List<Turnover>());

            return result;
        }

        private async Task<Result> SetUnsuccessResult(IRequestManager requestManager, int inputRscode, string extraData = null)
        {
            var message = await requestManager.GetResultMessageByRsCode(inputRscode);
            var rsCode = GetShaparakErrorCode(inputRscode);
            var errors = new List<Error>
            {
                Error.Set(rsCode, message.EnMessage, extraData)
            };
            var result = Result.Set(errors: errors);

            return result;
        }

        private bool IsFilteredResponseByTimeHaveItem(DispatcherMessage dispatcherMessage, string time, string date)
        {
            var fromDate = DateTime.Parse(dispatcherMessage.GetExtraValue<string>("FromDate"));
            var toDate = DateTime.Parse(dispatcherMessage.GetExtraValue<string>("ToDate"));
            var coreDate = DateTime.Parse(date);

            if (coreDate.Date == fromDate.Date)
            {
                var coreSrtTime = time.Replace(".", ":").Substring(0, 8);
                TimeSpan coreTime = TimeSpan.Parse(coreSrtTime);
                TimeSpan fromTime = TimeSpan.Parse(dispatcherMessage.GetExtraValue<string>("FromTime"));
                if (coreTime < fromTime)
                    return false;
            }

            if (coreDate.Date == toDate.Date)
            {
                var coreSrtTime = time.Replace(".", ":").Substring(0, 8);
                TimeSpan coreTime = TimeSpan.Parse(coreSrtTime);
                TimeSpan toTime = TimeSpan.Parse(dispatcherMessage.GetExtraValue<string>("ToTime"));
                if (coreTime > toTime)
                    return false;
            }

            return true;
        }

        private bool IsFilteredResponseByDescriptionHaveItem(DispatcherMessage dispatcherMessage, string articleDescription, string voucherDescription, Turnover turnover, string description)
        {
            var descriptionSections = description.Split('^');
            var referenceNumber = string.Empty;

            if (descriptionSections is null || descriptionSections.Count() != 4)
            {
                if (!string.IsNullOrWhiteSpace(voucherDescription))
                    return false;

                if (!string.IsNullOrWhiteSpace(articleDescription))
                {
                    if (articleDescription.Contains("%") || articleDescription.Contains("_"))
                    {
                        var plainVoucherDescription = articleDescription.Replace('%', ' ').Replace('_', ' ').Trim();
                        if (description.Contains(plainVoucherDescription))
                            turnover.articleDescription = description;
                        else
                            return false;
                    }
                    else
                    {
                        if (description.Trim() == articleDescription.Trim())
                            turnover.articleDescription = description;
                        else
                            return false;
                    }
                }
                else
                    turnover.articleDescription = description;
            }
            else
            {
                var transferDescription = descriptionSections[1];
                var statementDescription = descriptionSections[0];
                referenceNumber = descriptionSections[2];

                if (!string.IsNullOrWhiteSpace(voucherDescription))
                {
                    if (voucherDescription.Contains("%") || voucherDescription.Contains("_"))
                    {
                        var plainVoucherDescription = voucherDescription.Replace('%', ' ').Replace('_', ' ').Trim();
                        if (transferDescription.Contains(plainVoucherDescription))
                            turnover.voucherDescription = transferDescription;
                        else
                            return false;
                    }
                    else
                    {
                        if (transferDescription.Trim() == voucherDescription.Trim())
                            turnover.voucherDescription = transferDescription;
                        else
                            return false;
                    }
                }
                else
                    turnover.voucherDescription = transferDescription;

                if (!string.IsNullOrWhiteSpace(articleDescription))
                {
                    if (articleDescription.Contains("%") || articleDescription.Contains("_"))
                    {
                        var plainVoucherDescription = articleDescription.Replace('%', ' ').Replace('_', ' ').Trim();
                        if (statementDescription.Contains(plainVoucherDescription))
                            turnover.articleDescription = statementDescription;
                        else
                            return false;
                    }
                    else
                    {
                        if (description.Trim() == articleDescription.Trim())
                            turnover.articleDescription = statementDescription;
                        else
                            return false;
                    }
                }
                else
                    turnover.articleDescription = statementDescription;
            }

            var referenceNumbers = dispatcherMessage.GetExtraValue<List<string>>("ReferenceNumbers");
            if (referenceNumbers != null && referenceNumbers.Any())
            {
                if (referenceNumbers.Contains(referenceNumber))
                    turnover.referenceNumber = referenceNumber;
                else
                    return false;

            }
            else
                turnover.referenceNumber = referenceNumber;

            return true;
        }

        private bool IsValidAmount(string fromAmount, string toAmount, long amount)
        {
            if (!string.IsNullOrWhiteSpace(fromAmount))
            {
                long.TryParse(fromAmount, out long longFromAmount);

                if (amount < longFromAmount)
                    return false;
            }

            if (!string.IsNullOrWhiteSpace(toAmount))
            {
                long.TryParse(toAmount, out long longToAmount);
                if (amount > longToAmount)
                    return false;
            }

            return true;
        }

        private bool IsFilteredResponseByAmountHaveItem(Turnover turnovers, string turnoverType, string debtorAmount, string creditorAmount, string transactionAmount)
        {
            if (!string.IsNullOrWhiteSpace(turnoverType))
            {
                if (turnoverType == "0")
                {
                    if (!string.IsNullOrWhiteSpace(debtorAmount))
                    {
                        turnovers.amount = debtorAmount.ToSafeLong();
                        turnovers.turnoverType = 0;
                    }
                    else
                        return false;
                }
                else if (turnoverType == "1")
                {
                    if (!string.IsNullOrWhiteSpace(creditorAmount))
                    {
                        turnovers.turnoverType = 1;
                        turnovers.amount = creditorAmount.ToSafeLong();
                    }
                    else
                        return false;
                }
            }
            else
            {
                turnovers.turnoverType = string.IsNullOrWhiteSpace(debtorAmount) ? 1 : 0;
                turnovers.amount = transactionAmount.ToSafeLong();
            }

            return true;
        }

        private int GetShaparakErrorCode(int rsCode)
        {
            var shaparakMapping = new Dictionary<int, int>
            {
                { 0, 0 },
                { 3, 1735 },
                { 5, 1379 },
                { 6,1128}
            };

            var errorCode = shaparakMapping.Where(x => x.Value == rsCode).FirstOrDefault().Key;
            return errorCode;
        }

        #endregion
    }
}
