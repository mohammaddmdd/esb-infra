using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.Models;
using InstallmentVO = ServiceBus.ApiGateway.BTM.DomainModels.InstallmentVO;
using InstallmentPaymentVO = ServiceBus.ApiGateway.BTM.DomainModels.InstallmentPaymentVO;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ReceivePodInstallmentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        #region PrivateMethods
        private ReceivePodInstallmentTransaction GetDbModel(ReceivePodInstallmentTransaction transactionObject)
        {
            if (transactionObject == null)
                return null;
            return new ReceivePodInstallmentTransaction
            {
                TransactionId = transactionObject.TransactionId,
                EffectiveDate = transactionObject.EffectiveDate,
                FileNumber = transactionObject.FileNumber,
                SourceAccount = transactionObject.SourceAccount,
                TransactionCode = transactionObject.TransactionCode,
                Type = transactionObject.Type,
                Amount = transactionObject.Amount,
                AssuranceSerials = transactionObject.AssuranceSerials,
                UsedCosts = transactionObject.UsedCosts,
                InsertDate = DateTime.Now,
                IsSuccess = transactionObject.IsSuccess,
                TransactionType = TransactionKind.ReceiveInstallmentPodReverse,
                ErrorCode = transactionObject.ErrorCode,
                Message = transactionObject.Message,
                CreateDateTime = transactionObject.CreateDateTime,
                FlowIndex = transactionObject.FlowIndex,
                RequestZone = transactionObject.RequestZone,
                BaseDateTime = transactionObject.BaseDateTime

            };
        }
        #endregion

        #region Reverse Methods
        private async Task<(bool, SearchLoanFile)> DoReverseByFileNumber(string reqId, string trxId, string reqTrxId, ReceivePodInstallmentTransaction dbInsertModel, ReceivePodInstallmentTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to ReceivePodInstallmentReverseTrxRev ByFileNum Tid:{trxId} - trxCode:{dbModel.TransactionCode}");

            var revResult = false;

            if (string.IsNullOrEmpty(dbModel.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, dbModel.RequestZone, dbModel.InsertDate);
                dbModel.TransactionCode = trxCodeResponse.TrxCode;
                dbInsertModel.RsCode = trxCodeResponse.RsCode;
                dbInsertModel.Message = trxCodeResponse.Message;
                dbInsertModel.ErrorCode = trxCodeResponse.ErrorCode;
                if (!trxCodeResponse.IsSuccess)
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode RTid:{reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (string.IsNullOrEmpty(dbModel.TransactionCode) || _options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(dbModel.TransactionCode, StringComparison.OrdinalIgnoreCase)))
                return (revResult, null);

            var response = await _reverseHandler.SendReverseByTrxCodeFileNumberPad(reqId, dbModel.TransactionCode, dbModel.FileNumber, dbModel.RequestZone);
            return await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);

        }
        private async Task<(bool, SearchLoanFile)> CalcReverseResponse(string reqId, string trxId, string response, ReceivePodInstallmentTransaction dbInsertModel, ReceivePodInstallmentTransaction dbModel)
        {
            var isSuccess = false;
            SearchLoanFile searchLoanFile = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => serializedResult = await response.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ServiceBus.ApiGateway.BTM.ResponseModels.List>());

                    switch (serializedResult)
                    {
                        case ServiceBus.ApiGateway.BTM.ResponseModels.List model:
                            {
                                var loanFileResult = model.SearchLoanFileVO?.FirstOrDefault();

                                dbInsertModel.ErrorCode = loanFileResult?.RsCode;
                                dbInsertModel.Message = loanFileResult?.ErrorMessage;
                                searchLoanFile = new SearchLoanFile()
                                {
                                    Number = loanFileResult?.Number,
                                    Title = loanFileResult?.Title,
                                    RequestDate = loanFileResult?.RequestDate,
                                    ApprovedAmount = loanFileResult?.ApprovedAmount,
                                    ApprovedDuration = loanFileResult?.ApprovedDuration,
                                    CurrencyName = loanFileResult?.CurrencyName,
                                    CurrencySwiftCode = loanFileResult?.CurrencySwiftCode,
                                    DebtAmount = loanFileResult?.DebtAmount,
                                    DeliveryDateFirstUnPayedInstallment = loanFileResult?.DeliveryDateFirstUnPayedInstallment,
                                    DiscountAmount = loanFileResult?.DiscountAmount,
                                    EndDate = loanFileResult?.EndDate,
                                    FileState = loanFileResult?.FileState,
                                    FileStatus = loanFileResult?.FileStatus,
                                    FirstUnPayedInstallmentNumber = loanFileResult?.FirstUnPayedInstallmentNumber,
                                    GrantDate = loanFileResult?.GrantDate,
                                    InstallmentCount = loanFileResult?.InstallmentCount,
                                    RemainingMainAmount = loanFileResult?.RemainingMainAmount,
                                    PayedAmount = loanFileResult?.PayedAmount,
                                    RequestedAmount = loanFileResult?.RequestedAmount,
                                    LoanTypeCode = loanFileResult?.LoanTypeCode,
                                    LoanTypeName = loanFileResult?.LoanTypeName,
                                    RequestedDuration = loanFileResult?.RequestedDuration,
                                    InstallmentDetails = loanFileResult?.InstallmentVOs.InstallmentVO.Select(x =>
                                        new InstallmentVO
                                        {
                                            Amount = x.Amount,
                                            DeliveryDate = x.DeliveryDate,
                                            InstallmentNumber = x.InstallmentNumber,
                                            InstallmentPenalty = x.InstallmentPenalty,
                                            Interest = x.Interest,
                                            IsAfterDelivery = x.IsAfterDelivery,
                                            IsDoubtful = x.IsDoubtful,
                                            IsOverUsance = x.IsOverUsance,
                                            IsPayed = x.IsPayed,
                                            IsPostPoned = x.IsPostPoned,
                                            PaymentStatus = x.PaymentStatus,
                                            Penalty = x.Penalty,
                                            InstallmentPayments = x.InstallmentPaymentVOs.InstallmentPaymentVO.Select(
                                                i => new InstallmentPaymentVO
                                                {
                                                    Amount = i.Amount,
                                                    Date = i.Date,
                                                    Interest = i.Interest,
                                                    PaymentForType = i.PaymentForType,
                                                    Penalty = i.Penalty,
                                                    TransactionCode = i.TransactionCode

                                                }).ToList()

                                        }).ToList()
                                };


                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                dbInsertModel.ErrorCode = generalModel.rsCode;
                                dbInsertModel.Message = generalModel.errorMessage;
                                break;
                            }
                        default: break;
                    }
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }


                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.ReceivePodInstallment, dbInsertModel.ErrorCode, dbModel.InsertDate);
                isSuccess = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = isSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ReceivePodInstallment Tid:{trxId} - res:{isSuccess}");

            return (isSuccess, searchLoanFile);
        }
        #endregion
        public ReceivePodInstallmentReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }
        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            throw new NotImplementedException();
        }
        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.ReceiveInstallmentPodReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ReceiveInstallmentPodReverse.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.ReceivePodInstallmentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ReceiveInstallmentPodReverse.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ReceiveInstallmentPodReverse.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var receivePodInstallmentTransaction = GetDbModel(transaction);

                    var (isSuccess, reverseResult) = await DoReverseByFileNumber(reqId, trxId, reqTrxId, receivePodInstallmentTransaction, transaction);
                    revResult.IsSuccess = isSuccess;
                    revResult.Message = receivePodInstallmentTransaction.Message;
                    receivePodInstallmentTransaction.InsertDate = DateTime.Now;
                    receivePodInstallmentTransaction.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? ReceivePodInstallmentReverseResult.Set(reverseResult, receivePodInstallmentTransaction.InsertDate, receivePodInstallmentTransaction.TransactionType) : null;
                    await dc.ReceivePodInstallmentTransactions.AddAsync(receivePodInstallmentTransaction);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ReceivePodInstallmentReverseTrx.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ReceivePodInstallmentReverseTrx.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

    }
}
