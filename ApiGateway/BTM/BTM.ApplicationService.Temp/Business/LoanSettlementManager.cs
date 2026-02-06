using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.InstallmentPaymentTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Business
{

    public class LoanSettlementManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.LoanSettlement;

        public LoanSettlementManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByFileNumber(string reqId, string trxId, string reqTrxId, InstallmentPaymentTransaction newTrx, InstallmentPaymentTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to LoanSettleTrxRev ByFileNum Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

            bool revResult = false;

            if (string.IsNullOrEmpty(originalTrx.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
                originalTrx.TransactionCode = trxCodeResponse.TrxCode;
                newTrx.RsCode = trxCodeResponse.RsCode;
                newTrx.Message = trxCodeResponse.Message;
                newTrx.ErrorCode = trxCodeResponse.ErrorCode;
                if (!trxCodeResponse.IsSuccess)
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode RTid:{reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (!string.IsNullOrEmpty(originalTrx.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var metaData = originalTrx.MetaData?
                    .ToSafeString()
                    .DecryptText(_options.Esb.SymmetricKey)?
                    .JsonDeserialize<MetaData>();

                if (!string.IsNullOrEmpty(token))
                {
                    _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                    metaData.AccessToken = token;
                }

                var response = await _reverseHandler.SendReverseLoanSettleByTrxCodeFileNumber(reqId, originalTrx.TransactionCode, originalTrx.FileNumber, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone),
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), metaData, originalTrx.Location);
                revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            }

            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, InstallmentPaymentTransaction newTrx, InstallmentPaymentTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to LoanSettleTrxRev ByTrxCode Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

            bool revResult = false;

            if (string.IsNullOrEmpty(originalTrx.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));

                originalTrx.TransactionCode = trxCodeResponse.TrxCode;
                newTrx.RsCode = trxCodeResponse.RsCode;
                newTrx.Message = trxCodeResponse.Message;
                newTrx.ErrorCode = trxCodeResponse.ErrorCode;
                if (!trxCodeResponse.IsSuccess)
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode RTid:{reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (!string.IsNullOrEmpty(originalTrx.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var response = await _reverseHandler.SendReverseByTrxCode(reqId, originalTrx.TransactionCode, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
                revResult = CalcReverseResponse(reqId, trxId, response, newTrx);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentTrxRev ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{originalTrx.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, InstallmentPaymentTransaction newTrx, InstallmentPaymentTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => serializedResult = await response.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<InstallmentRaymentReverseResponse>());

                    switch (serializedResult)
                    {
                        case InstallmentRaymentReverseResponse model:
                            {
                                var loanFileResult = model.SearchLoanFileVO?.FirstOrDefault();
                                newTrx.ErrorCode = loanFileResult?.RsCode;
                                newTrx.Message = loanFileResult?.ErrorMessage;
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.LoanSettlement, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - LoanSettleCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }


        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, InstallmentPaymentTransaction newTrx)
        {
            _logger.LogInformation($"RId- {reqId} - CalcReverseByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            newTrx.ErrorCode = response.ErrorCode;
            newTrx.Message = response.Message;
            newTrx.RsCode = response.RsCode;
            newTrx.TransactionCode = response.TransactionCode;
            newTrx.IsSuccess = response.IsSuccess;
            return response.IsSuccess;
        }
        #endregion

        #region PrivateMethods

        private InstallmentPaymentTransaction GetDbModel(InstallmentPaymentTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new InstallmentPaymentTransaction
            {
                Transaction = transaction.Transaction,
                Type = transaction.Type,
                TransactionType = TransactionKind.LoanSettlementReverse,
                EffectiveDate = transaction.EffectiveDate,
                FileNumber = transaction.FileNumber,
                Amount = transaction.Amount,
                SourceAccount = transaction.SourceAccount,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                MetaData = transaction.MetaData,
                Location = transaction.Location
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to LoanSettleTrx.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.InstallmentPaymentTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - LoanSettlePayTrx.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.LoanSettlementReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.LoanSettlementReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.LoanSettlement);

                    if (transaction != null)
                    {
                        var installmentPaymentTran = GetDbModel(transaction);


                        if (string.IsNullOrWhiteSpace(transaction.FileNumber))
                        {
                            _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V01 FileNumber notExist Tid:{trxId}");
                            return revResult;
                        }
                        revResult.IsSuccess = await DoReverseByFileNumber(reqId, trxId, reqTrxId, installmentPaymentTran, transaction, token);

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = installmentPaymentTran;

                        installmentPaymentTran.InsertDate = DateTime.Now;
                        installmentPaymentTran.IsSuccess = revResult.IsSuccess;
                        await dc.InstallmentPaymentTransactions.AddAsync(installmentPaymentTran);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - LoanSettleTrx.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.LoanSettlement);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to LoanSettleTrx.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.InstallmentPaymentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var newTrx = GetDbModel(transaction);

                    if (string.IsNullOrWhiteSpace(transaction.FileNumber))
                    {
                        _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V02 FileNumber notExist Tid:{trxId}");
                        return revResult;
                    }
                    revResult.IsSuccess = await DoReverseByFileNumber(reqId, trxId, reqTrxId, newTrx, transaction, token);

                    revResult.Message = newTrx.Message;
                    newTrx.InsertDate = DateTime.Now;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? InstallmentPaymentReverseResult.Set(newTrx) : null;
                    await dc.InstallmentPaymentTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - LoanSettleTrx.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - LoanSettleTrx.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
