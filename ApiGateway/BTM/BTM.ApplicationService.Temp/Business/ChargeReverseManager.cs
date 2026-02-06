using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.ChargingTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ChargeReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.ComprehensiveChargePayment;

        public ChargeReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private ChargingTransaction GetDbModel(ChargingTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new ChargingTransaction
            {
                SerialNum = transaction.SerialNum,
                ReferenceNo = transaction.ReferenceNo,
                TraceNo = transaction.TraceNo,
                InsertDate = DateTime.Now,
                TransactionType = TransactionKind.ComprehensiveChargePaymentReverse
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChargeRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var chargingTransactions = dc.ChargingTransactions.Where(a => a.TransactionId == trxId);

                    if (!chargingTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (chargingTransactions.Any(a => a.TransactionType == TransactionKind.ComprehensiveChargePaymentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V01 already rev Tid:{trxId}");
                        return (chargingTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveChargePaymentReverse && a.IsSuccess), true);
                    }

                    var originalTrx = chargingTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveChargePayment
                                                                        && !string.IsNullOrEmpty(a.Guid)
                                                                        && !string.IsNullOrEmpty(a.ProductItems)
                                                                        && !string.IsNullOrEmpty(a.TraceNo)
                                                                        && !string.IsNullOrEmpty(a.ReferenceNo));
                    if (originalTrx != null)
                    {
                        var reqObj = new
                        {
                            originalTrx.Guid,
                            originalTrx.ProductItems,
                            originalTrx.TraceNo,
                            originalTrx.ReferenceNo
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(originalTrx.Transaction.EsbRequestZone), _options.Esb.ChargingReverseUrl, _options.Esb.ApiKey);

                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Charge, result.RsCode.ToString(), originalTrx.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = GetDbModel(originalTrx);
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - ChargeTrx.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ChargeTrx.V01 Tid:{reqTrxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ChargeTrx.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.ComprehensiveChargePayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChargeRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var chargingTransaction = dc.ChargingTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (chargingTransaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!chargingTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != chargingTransaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{chargingTransaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    if (string.IsNullOrEmpty(chargingTransaction.Guid) ||
                        string.IsNullOrEmpty(chargingTransaction.ProductItems) ||
                        string.IsNullOrEmpty(chargingTransaction.TraceNo) ||
                        string.IsNullOrEmpty(chargingTransaction.ReferenceNo))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V02 RevObject Empty Tid:{trxId}");
                        revResult.RsCode = 1785;
                        revResult.Message = "جزئیات تراکنش یافت نشد";
                        return revResult;
                    }

                    var reqObj = new
                    {
                        chargingTransaction.Guid,
                        chargingTransaction.ProductItems,
                        chargingTransaction.TraceNo,
                        chargingTransaction.ReferenceNo
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(chargingTransaction.Transaction.EsbRequestZone), _options.Esb.ChargingReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Charge, result.RsCode.ToString(), chargingTransaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ? ChargingReverseResult.Set(GetDbModel(chargingTransaction)) : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ChargeTrx.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ChargeTrx.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
