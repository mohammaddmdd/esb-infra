using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using InstallmentVO = ServiceBus.ApiGateway.BTM.DomainModels.InstallmentVO;
using InstallmentPaymentVO = ServiceBus.ApiGateway.BTM.DomainModels.InstallmentPaymentVO;
using BTM.Domain.ReceivePodInstallmentTransactions;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ReceivePodInstallmentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.ReceiveInstallmentPod;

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
                InterestSourceAccount = transactionObject.InterestSourceAccount,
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
                DestinationZone = transactionObject.DestinationZone,
                BaseDateTime = transactionObject.BaseDateTime,
                MetaData = transactionObject.MetaData,
                Location = transactionObject.Location
            };
        }
        #endregion

        #region Reverse Methods
        private async Task<(bool, SearchLoanFile)> DoReverseByFileNumber(string reqId, string trxId, string reqTrxId, ReceivePodInstallmentTransaction newTrx, ReceivePodInstallmentTransaction originalTrx, string token = null)
        {
            _logger.LogInformation($"RId- {reqId} - Try to ReceivePodInstallmentReverseTrxRev ByFileNum Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

            var revResult = false;
            var metaData = originalTrx.MetaData?
                            .ToSafeString()
                            .DecryptText(_options.Esb.SymmetricKey)?
                            .JsonDeserialize<MetaData>();
            if (!string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                metaData.AccessToken = token;
            }

            if (string.IsNullOrEmpty(originalTrx.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), metaData);
                originalTrx.TransactionCode = trxCodeResponse.TrxCode;
                newTrx.RsCode = trxCodeResponse.RsCode;
                newTrx.Message = trxCodeResponse.Message;
                newTrx.ErrorCode = trxCodeResponse.ErrorCode;
                if (!trxCodeResponse.IsSuccess)
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode RTid:{reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (string.IsNullOrEmpty(originalTrx.TransactionCode) || _options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
                return (revResult, null);

            var response = await _reverseHandler.SendReverseByTrxCodeFileNumberlocationPad(reqId, originalTrx.TransactionCode, originalTrx.FileNumber, newTrx.Location, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone),
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), metaData);
            return await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);

        }
        private async Task<(bool, SearchLoanFile)> CalcReverseResponse(string reqId, string trxId, string response, ReceivePodInstallmentTransaction newTrx, ReceivePodInstallmentTransaction originalTrx)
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
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModels.List>());

                    switch (serializedResult)
                    {
                        case ResponseModels.List model:
                            {
                                var loanFileResult = model.SearchLoanFileVO?.FirstOrDefault();

                                newTrx.ErrorCode = loanFileResult?.RsCode;
                                newTrx.Message = loanFileResult?.ErrorMessage;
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
                                newTrx.ErrorCode = generalModel.rsCode;
                                newTrx.Message = generalModel.errorMessage;
                                break;
                            }
                        default: break;
                    }
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }


                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.ReceivePodInstallment, newTrx.ErrorCode, originalTrx.InsertDate);
                isSuccess = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = isSuccess;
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
        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }
        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.ReceiveInstallmentPodReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ReceiveInstallmentPodReverse.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var podInstallments = dc.ReceivePodInstallmentTransactions.Where(t => t.TransactionId == trxId).AsEnumerable();
                    var transaction = podInstallments.FirstOrDefault(w => w.RequestId == reqId);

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

                    var (isSuccess, reverseResult) = await DoReverseByFileNumber(reqId, trxId, reqTrxId, receivePodInstallmentTransaction, transaction, token);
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
