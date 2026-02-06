using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using BTM.Domain.ArdPayments.Entities;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models;
using BTM.ApplicationService.Temp.Helpers;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ArdReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.ArdPayment;


        public ArdReverseManager(
            Options options,
            ILogger logger,
            IReverseHandler reverseHandler,
            IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByBillSerial(string reqId, string trxId, ArdTransaction newTrx, ArdTransaction originalTrx)
        {
            var response = await _reverseHandler.SendReverseByBillSerial(reqId, originalTrx.BillSerialNumber, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone),
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, ArdTransaction newTrx, ArdTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to ArdRev ByTrxCode. Tid: {trxId}, trxCode: {originalTrx.TransactionCode}.");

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
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode. RTid: {reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (!string.IsNullOrEmpty(originalTrx.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var response = await _reverseHandler.SendReverseByTrxCode(reqId, originalTrx.TransactionCode, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate, 
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
                revResult = CalcReverseResponse(reqId, trxId, response, newTrx);
            }

            _logger.LogInformation($"RId- {reqId} - ArdRev ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{originalTrx.TransactionCode}");
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, ArdTransaction newTrx, ArdTransaction originalTrx)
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
                                newTrx.ErrorCode = tranMoneyReturn?.RsCode;
                                newTrx.Message = tranMoneyReturn?.ErrorMessage;
                                newTrx.DocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                newTrx.SecondDocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                newTrx.TransactionCode = tranMoneyReturn?.TransactionCode;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                newTrx.ErrorCode = generalModel.rsCode;
                                newTrx.Message = generalModel.errorMessage;
                                newTrx.TransactionCode = generalModel.transactionCode;
                                break;
                            }
                    }
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }
                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Ard, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;
                newTrx.State = revResult ? ArdInvoiceTransferState.ReverseSucceeded : ArdInvoiceTransferState.ReverseFailed;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ArdCalcRevByBillSerial Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, ArdTransaction newTrx)
        {
            _logger.LogInformation($"RId- {reqId} - ArdCalcRevByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            newTrx.ErrorCode = response.ErrorCode;
            newTrx.Message = response.Message;
            newTrx.RsCode = response.RsCode;
            newTrx.TransactionCode = response.TransactionCode;
            newTrx.IsSuccess = response.IsSuccess;
            newTrx.DocNumber = response.DocNumber;
            newTrx.SecondDocNumber = response.SecondDocNumber;
            newTrx.State = response.IsSuccess ? ArdInvoiceTransferState.ReverseSucceeded : newTrx.State;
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
                //RequestZone = transaction.RequestZone,
                CreateDateTime = transaction.CreateDateTime,
                TokenId = transaction.TokenId,
                DocNumber = transaction.DocNumber,
                BaseDateTime = transaction.BaseDateTime,
                State = transaction.State,
                DestinationZone = transaction.DestinationZone,
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);

            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ArdRev.V01 Tid:{trxId} - RTid: {reqTrxId}");
                using (var dc = new TransactionsContext())
                {
                    var ardTransactions = dc.ArdTransactions.Where(a => a.TransactionId == trxId);

                    if (!ardTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V01 notExist. Tid: {trxId}");
                        return (null, false);
                    }

                    if (ardTransactions.Any(a => a.State == ArdInvoiceTransferState.ReverseSucceeded))
                    {
                        _logger.LogInformation($"RId- {reqId} - ArdRev.V01 already rev Tid:{trxId}");
                        return (ardTransactions.FirstOrDefault(a => a.State == ArdInvoiceTransferState.ReverseSucceeded), true);
                    }

                    var originalTrx = ardTransactions.FirstOrDefault(a => a.State != ArdInvoiceTransferState.ReverseFailed);
                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        if (_options.Btm.IssueReverseByTrxCode && originalTrx.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, originalTrx);
                        else
                        {
                            if (string.IsNullOrEmpty(originalTrx.BillSerialNumber))
                            {
                                _logger.LogInformation($"RId- {reqId} - ArdRev.V01 notExist BillNum. Tid: {trxId}");
                                return (null, false);
                            }
                            revResult.IsSuccess = await DoReverseByBillSerial(reqId, trxId, newTrx, originalTrx);
                        }

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.ArdTransactions.AddAsync(newTrx);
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

        public virtual async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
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


