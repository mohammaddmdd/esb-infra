using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class BillReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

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

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BillRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.BillChargeTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.ComprehensiveBillPaymentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveBillPaymentReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveBillPayment
                                                                   && !string.IsNullOrEmpty(a.Guid)
                                                                   && !string.IsNullOrEmpty(a.PaymentId)
                                                                   && !string.IsNullOrEmpty(a.BillId)
                                                                   && !string.IsNullOrEmpty(a.TraceNo)
                                                                   && !string.IsNullOrEmpty(a.ReferenceNo));
                    if (transaction != null)
                    {
                        var reqObj = new
                        {
                            transaction.Guid,
                            transaction.PaymentId,
                            transaction.BillId,
                            transaction.TraceNo,
                            transaction.ReferenceNo
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, transaction.RequestZone, _options.Esb.BillChargeReverseUrl, _options.Esb.ApiKey);
                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Bill, result.RsCode.ToString(), transaction.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = GetDbModel(transaction);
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

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.ComprehensiveBillPayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BillRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.BillChargeTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    if (string.IsNullOrEmpty(transaction.Guid) ||
                        string.IsNullOrEmpty(transaction.PaymentId) ||
                        string.IsNullOrEmpty(transaction.BillId) ||
                        string.IsNullOrEmpty(transaction.TraceNo) ||
                        string.IsNullOrEmpty(transaction.ReferenceNo))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillRev.V02 RevObject notExist Tid:{trxId}");
                        revResult.RsCode = 1785;
                        revResult.Message = "جزئیات تراکنش یافت نشد";
                        return revResult;
                    }

                    var reqObj = new
                    {
                        transaction.Guid,
                        transaction.PaymentId,
                        transaction.BillId,
                        transaction.TraceNo,
                        transaction.ReferenceNo
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, transaction.RequestZone, _options.Esb.BillChargeReverseUrl, _options.Esb.ApiKey);
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Bill, result.RsCode.ToString(), transaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ? BillChargeReverseResult.Set(GetDbModel(transaction)) : null;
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
