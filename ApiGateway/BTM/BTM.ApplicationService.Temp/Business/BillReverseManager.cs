using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.BillChargeTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class BillReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.BillPayment;

        public BillReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private BillChargeTransaction GetDbModel(BillChargeTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new BillChargeTransaction
            {
                FileNumber = transaction.FileNumber,
                BillId = transaction.BillId,
                ReferenceNo = transaction.ReferenceNo,
                TraceNo = transaction.TraceNo,
                InsertDate = DateTime.Now,
                TransactionType = TransactionKind.ComprehensiveBillPaymentReverse
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BillRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var billChargeTransactions = dc.BillChargeTransactions.Where(a => a.TransactionId == trxId);

                    if (!billChargeTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (billChargeTransactions.Any(a => a.TransactionType == TransactionKind.ComprehensiveBillPaymentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V01 already rev Tid:{trxId}");
                        return (billChargeTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveBillPaymentReverse && a.IsSuccess), true);
                    }

                    var originalTrx = billChargeTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveBillPayment
                                                                   && !string.IsNullOrEmpty(a.Guid)
                                                                   && !string.IsNullOrEmpty(a.PaymentId)
                                                                   && !string.IsNullOrEmpty(a.BillId)
                                                                   && !string.IsNullOrEmpty(a.TraceNo)
                                                                   && !string.IsNullOrEmpty(a.ReferenceNo));
                    if (originalTrx != null)
                    {
                        var reqObj = new
                        {
                            originalTrx.Guid,
                            originalTrx.PaymentId,
                            originalTrx.BillId,
                            originalTrx.TraceNo,
                            originalTrx.ReferenceNo
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(originalTrx.Transaction.EsbRequestZone), _options.Esb.BillChargeReverseUrl, _options.Esb.ApiKey);
                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Bill, result.RsCode.ToString(), originalTrx.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = GetDbModel(originalTrx);
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - BillRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - BillRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - BillRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.ComprehensiveBillPayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BillRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var billChargeTransactions = dc.BillChargeTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (billChargeTransactions == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!billChargeTransactions.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != billChargeTransactions.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{billChargeTransactions.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    if (string.IsNullOrEmpty(billChargeTransactions.Guid) ||
                        string.IsNullOrEmpty(billChargeTransactions.PaymentId) ||
                        string.IsNullOrEmpty(billChargeTransactions.BillId) ||
                        string.IsNullOrEmpty(billChargeTransactions.TraceNo) ||
                        string.IsNullOrEmpty(billChargeTransactions.ReferenceNo))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V02 RevObject notExist Tid:{trxId}");
                        revResult.RsCode = 1785;
                        revResult.Message = "جزئیات تراکنش یافت نشد";
                        return revResult;
                    }

                    var reqObj = new
                    {
                        billChargeTransactions.Guid,
                        billChargeTransactions.PaymentId,
                        billChargeTransactions.BillId,
                        billChargeTransactions.TraceNo,
                        billChargeTransactions.ReferenceNo
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(billChargeTransactions.Transaction.EsbRequestZone), _options.Esb.BillChargeReverseUrl, _options.Esb.ApiKey);
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Bill, result.RsCode.ToString(), billChargeTransactions.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ? BillChargeReverseResult.Set(GetDbModel(billChargeTransactions)) : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - BillRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - BillRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
