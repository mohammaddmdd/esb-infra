using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{

    public class InstallmentPaymentManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public InstallmentPaymentManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByFileNumber(string reqId, string trxId, string reqTrxId, InstallmentPaymentTransaction dbInsertModel, InstallmentPaymentTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to InstallmentTrxRev ByFileNum Tid:{trxId} - trxCode:{dbModel.TransactionCode}");

            bool revResult = false;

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

            if (!string.IsNullOrEmpty(dbModel.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(dbModel.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var response = await _reverseHandler.SendReverseByTrxCodeFileNumber(reqId, dbModel.TransactionCode, dbModel.FileNumber, dbModel.RequestZone);
                revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            }

            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, InstallmentPaymentTransaction dbInsertModel, InstallmentPaymentTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to InstallmentTrxRev ByTrxCode Tid:{trxId} - trxCode:{dbModel.TransactionCode}");

            bool revResult = false;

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

            if (!string.IsNullOrEmpty(dbModel.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(dbModel.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var response = await _reverseHandler.SendReverseByTrxCode(reqId, dbModel.TransactionCode, dbModel.RequestZone, dbModel.InsertDate);
                revResult = CalcReverseResponse(reqId, trxId, response, dbInsertModel);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentTrxRev ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{dbModel.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, InstallmentPaymentTransaction dbInsertModel, InstallmentPaymentTransaction dbModel)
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
                                dbInsertModel.ErrorCode = loanFileResult?.RsCode;
                                dbInsertModel.Message = loanFileResult?.ErrorMessage;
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Installment, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, InstallmentPaymentTransaction dbInsertModel)
        {
            _logger.LogInformation($"RId- {reqId} - CalcReverseByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            dbInsertModel.ErrorCode = response.ErrorCode;
            dbInsertModel.Message = response.Message;
            dbInsertModel.RsCode = response.RsCode;
            dbInsertModel.TransactionCode = response.TransactionCode;
            dbInsertModel.IsSuccess = response.IsSuccess;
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
                Type = transaction.Type,
                TransactionType = TransactionKind.InstallmentPaymentReverse,
                EffectiveDate = transaction.EffectiveDate,
                FileNumber = transaction.FileNumber,
                Amount = transaction.Amount,
                SourceAccount = transaction.SourceAccount,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to InstallmentTrx.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.InstallmentPaymentTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.InstallmentPaymentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.InstallmentPaymentReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.InstallmentPayment);

                    if (transaction != null)
                    {
                        var installmentPaymentTran = GetDbModel(transaction);

                        if (_options.Btm.InstallmentReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, installmentPaymentTran, transaction);
                        else
                        {
                            if (string.IsNullOrWhiteSpace(transaction.FileNumber))
                            {
                                _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V01 FileNumber notExist Tid:{trxId}");
                                return revResult;
                            }
                            revResult.IsSuccess = await DoReverseByFileNumber(reqId, trxId, reqTrxId, installmentPaymentTran, transaction);
                        }

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = installmentPaymentTran;

                        installmentPaymentTran.InsertDate = DateTime.Now;
                        installmentPaymentTran.IsSuccess = revResult.IsSuccess;
                        await dc.InstallmentPaymentTransactions.AddAsync(installmentPaymentTran);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V01 not Found Tid:{reqTrxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - InstallmentTrx.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");
            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.InstallmentPayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to InstallmentTrx.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.InstallmentPaymentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V02 notExist Tid:{trxId} - RTid:{reqTrxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var installmentPaymentTran = GetDbModel(transaction);

                    if (_options.Btm.InstallmentReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, installmentPaymentTran, transaction);
                    else
                    {
                        if (string.IsNullOrWhiteSpace(transaction.FileNumber))
                        {
                            _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V02 FileNumber notExist Tid:{trxId}");
                            return revResult;
                        }
                        revResult.IsSuccess = await DoReverseByFileNumber(reqId, trxId, reqTrxId, installmentPaymentTran, transaction);
                    }

                    revResult.Message = installmentPaymentTran.Message;
                    installmentPaymentTran.InsertDate = DateTime.Now;
                    installmentPaymentTran.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? InstallmentPaymentReverseResult.Set(installmentPaymentTran) : null;
                    await dc.InstallmentPaymentTransactions.AddAsync(installmentPaymentTran);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - InstallmentTrx.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentTrx.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
