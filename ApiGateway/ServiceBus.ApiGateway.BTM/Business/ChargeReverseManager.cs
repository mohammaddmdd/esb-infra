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
    public class ChargeReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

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

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChargeRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.ChargingTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.ComprehensiveChargePaymentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveChargePaymentReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.ComprehensiveChargePayment
                                                                        && !string.IsNullOrEmpty(a.Guid)
                                                                        && !string.IsNullOrEmpty(a.ProductItems)
                                                                        && !string.IsNullOrEmpty(a.TraceNo)
                                                                        && !string.IsNullOrEmpty(a.ReferenceNo));
                    if (transaction != null)
                    {
                        var reqObj = new
                        {
                            transaction.Guid,
                            transaction.ProductItems,
                            transaction.TraceNo,
                            transaction.ReferenceNo
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, transaction.RequestZone, _options.Esb.ChargingReverseUrl, _options.Esb.ApiKey);

                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Charge, result.RsCode.ToString(), transaction.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = GetDbModel(transaction);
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

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.ComprehensiveChargePayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChargeRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.ChargingTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    if (string.IsNullOrEmpty(transaction.Guid) ||
                        string.IsNullOrEmpty(transaction.ProductItems) ||
                        string.IsNullOrEmpty(transaction.TraceNo) ||
                        string.IsNullOrEmpty(transaction.ReferenceNo))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeRev.V02 RevObject Empty Tid:{trxId}");
                        revResult.RsCode = 1785;
                        revResult.Message = "جزئیات تراکنش یافت نشد";
                        return revResult;
                    }

                    var reqObj = new
                    {
                        transaction.Guid,
                        transaction.ProductItems,
                        transaction.TraceNo,
                        transaction.ReferenceNo
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, transaction.RequestZone, _options.Esb.ChargingReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Charge, result.RsCode.ToString(), transaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ? ChargingReverseResult.Set(GetDbModel(transaction)):null;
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
