using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Internal;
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
    public class ArdReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public ArdReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByBillSerial(string reqId, string trxId, ArdTransaction dbInsertModel, ArdTransaction dbModel)
        {
            var response = await _reverseHandler.SendReverseByBillSerial(reqId, dbModel.BillSerialNumber, dbModel.RequestZone);
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, ArdTransaction dbInsertModel, ArdTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to ArdRev ByTrxCode Tid:{trxId} - trxCode:{dbModel.TransactionCode}");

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

            _logger.LogInformation($"RId- {reqId} - ArdRev ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{dbModel.TransactionCode}");
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, ArdTransaction dbInsertModel, ArdTransaction dbModel)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async cancellationToken => serializedResult = await response.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                    switch (serializedResult)
                    {
                        case ResponseModel model:
                            {
                                var tranMoneyReturn = model.TransferMoneyReturnVOList?.FirstOrDefault();
                                dbInsertModel.ErrorCode = tranMoneyReturn?.RsCode;
                                dbInsertModel.Message = tranMoneyReturn?.ErrorMessage;
                                dbInsertModel.DocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                dbInsertModel.SecondDocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                dbInsertModel.TransactionCode = tranMoneyReturn?.TransactionCode;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                dbInsertModel.ErrorCode = generalModel.rsCode;
                                dbInsertModel.Message = generalModel.errorMessage;
                                dbInsertModel.TransactionCode = generalModel.transactionCode;
                                break;
                            }
                    }
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }
                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Ard, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;
                dbInsertModel.State = revResult ? ArdInvoiceTransferState.ReverseSucceeded : ArdInvoiceTransferState.ReverseFailed;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ArdCalcRevByBillSerial Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, ArdTransaction dbInsertModel)
        {
            _logger.LogInformation($"RId- {reqId} - ArdCalcRevByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            dbInsertModel.ErrorCode = response.ErrorCode;
            dbInsertModel.Message = response.Message;
            dbInsertModel.RsCode = response.RsCode;
            dbInsertModel.TransactionCode = response.TransactionCode;
            dbInsertModel.IsSuccess = response.IsSuccess;
            dbInsertModel.DocNumber = response.DocNumber;
            dbInsertModel.SecondDocNumber = response.SecondDocNumber;
            dbInsertModel.State = response.IsSuccess ? ArdInvoiceTransferState.ReverseSucceeded : dbInsertModel.State;
            return response.IsSuccess;
        }

        #endregion

        #region PrivateMethods

        private ArdTransaction GetDbModel(ArdTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new ArdTransaction
            {
                Message = transaction.Message,
                RsCode = transaction.RsCode,
                BillSerialNumber = transaction.BillSerialNumber,
                DestinationTransferInfoList = transaction.DestinationTransferInfoList,
                ErrorCode = transaction.ErrorCode,
                EscrowAccountNumber = transaction.EscrowAccountNumber,
                PaymentId = transaction.PaymentId,
                SecondDocNumber = transaction.SecondDocNumber,
                SecondPaymentId = transaction.SecondPaymentId,
                SecondaryBillSerialNumber = transaction.SecondaryBillSerialNumber,
                SourceAccountNumber = transaction.SourceAccountNumber,
                TotalAmount = transaction.TotalAmount,
                TransactionType = TransactionKind.ArdPaymentReverse,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                CreateDateTime = transaction.CreateDateTime,
                TokenId = transaction.TokenId,
                DocNumber = transaction.DocNumber,
                BaseDateTime = transaction.BaseDateTime,
                State = transaction.State
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);

            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ArdRev.V01 Tid:{trxId} - RTid:{reqTrxId}");
                using (var dc = new TransactionsContext())
                {
                    var ardTransactions = dc.ArdTransactions.Where(a => a.TransactionId == trxId);

                    if (!ardTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V01 notExist Tid:{trxId}");
                        return (null, false);
                    }

                    if (ardTransactions.Any(a => a.State == ArdInvoiceTransferState.ReverseSucceeded))
                    {
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V01 already rev Tid:{trxId}");
                        return (ardTransactions.FirstOrDefault(a => a.State == ArdInvoiceTransferState.ReverseSucceeded), true);
                    }

                    var transaction = ardTransactions.FirstOrDefault(a => a.State != ArdInvoiceTransferState.ReverseFailed);
                    if (transaction != null)
                    {
                        var ardTran = GetDbModel(transaction);

                        if (_options.Btm.IssueReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, ardTran, transaction);
                        else
                        {
                            if (string.IsNullOrEmpty(transaction.BillSerialNumber))
                            {
                                _logger.LogInformation($"RId- {reqId} - ArdRev.V01 notExist BillNumber Tid:{trxId}");
                                return (null, false);
                            }
                            revResult.IsSuccess = await DoReverseByBillSerial(reqId, trxId, ardTran, transaction);
                        }

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = ardTran;

                        ardTran.InsertDate = DateTime.Now;
                        ardTran.IsSuccess = revResult.IsSuccess;
                        await dc.ArdTransactions.AddAsync(ardTran);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ArdRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ArdRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.ArdPayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ArdRev.V02 Tid:{trxId} - RTid:{reqTrxId}");
                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.ArdTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var ardTran = GetDbModel(transaction);

                    if (_options.Btm.IssueReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, ardTran, transaction);
                    else
                    {
                        if (string.IsNullOrWhiteSpace(transaction.BillSerialNumber))
                        {
                            _logger.LogInformation($"RId- {reqId} - ArdRev.V02 BillSerialNumber notExist Tid:{trxId}");
                            return revResult;
                        }
                        revResult.IsSuccess = await DoReverseByBillSerial(reqId, trxId, ardTran, transaction);
                    }

                    revResult.Message = ardTran.Message;
                    ardTran.InsertDate = DateTime.Now;
                    ardTran.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? ArdReverseResult.Set(ardTran) : null;
                    await dc.ArdTransactions.AddAsync(ardTran);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ArdRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ArdRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}


