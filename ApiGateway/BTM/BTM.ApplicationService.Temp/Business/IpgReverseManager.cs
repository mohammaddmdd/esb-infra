using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.IPGTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class IpgReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.IPGInstallmentPayment;

        public IpgReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to IpgRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.IPGTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - IpgRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.InstallmentRepaymentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - IpgRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.InstallmentRepaymentReverse && a.IsSuccess), true);
                    }

                    var originalTrx = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.IPGInstallmentPayment);
                    if (originalTrx != null)
                    {
                        var reqObj = new
                        {
                            TransactionId = reqTrxId,
                            originalTrx.Amount
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(originalTrx.Transaction.EsbRequestZone), _options.Esb.IpgReverseUrl, _options.Esb.ApiKey);
                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Ipg, result.RsCode.ToString(), originalTrx.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = new IPGTransaction
                            {
                                //CardHolderName = originalTrx.CardHolderName,
                                //EncryptDestinationPAN = originalTrx.EncryptDestinationPAN,
                                //EncryptSourcePAN = originalTrx.EncryptSourcePAN,
                                //HashDestinationPAN = originalTrx.HashDestinationPAN,
                                //HashSourcePAN = originalTrx.HashSourcePAN,
                                //MaskDestinationPAN = originalTrx.MaskDestinationPAN,
                                //MaskSourcePAN = originalTrx.MaskSourcePAN,
                                //SeqNumber = originalTrx.SeqNumber,
                                //ClientIp = originalTrx.ClientIp,
                                //SpecialNumber = originalTrx.SpecialNumber,

                                TransactionType = TransactionKind.IPGInstallmentPaymentReverse,
                                InsertDate = DateTime.Now,
                                RequestZone = originalTrx.RequestZone,
                                DestinationZone = originalTrx.DestinationZone,
                                CreateDateTime = originalTrx.CreateDateTime,
                                TransactionId = originalTrx.TransactionId,

                                ReferenceNumber = originalTrx.ReferenceNumber,
                                TransactionDate = originalTrx.TransactionDate,
                                SeqCounter = originalTrx.SeqCounter,
                                Amount = originalTrx.Amount,
                                MTerminalType = originalTrx.MTerminalType,
                                TermId = originalTrx.TermId,
                                MerchantCode = originalTrx.MerchantCode,
                                UnqReferenceNumber = originalTrx.UnqReferenceNumber,
                                MaskedCardNumber = originalTrx.MaskedCardNumber,
                                HashedCardNumber = originalTrx.HashedCardNumber,
                                EncryptCardNumber = originalTrx.EncryptCardNumber,

                                RsCode = revResult.IsSuccess ? 1 : 0,
                                IsSuccess = revResult.IsSuccess
                            };
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - IpgRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - IpgRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - IpgRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.IPGInstallmentPayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to IpgRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.IPGTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - IpgRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - IpgRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var reqObj = new
                    {
                        TransactionId = reqTrxId,                        
                        Amount = transaction.Amount,
                        MerchantCode = transaction.MerchantCode,
                        TerminalCode = transaction.TermId,
                        Terminal = transaction.MTerminalType,
                        TransactionDate = transaction.TransactionDate,                        
                        TransKind = transaction.TransactionType,
                        ReferenceNumber = transaction.ReferenceNumber,
                        SeqCounter = transaction.SeqCounter,
                        CardNumber = transaction.EncryptCardNumber,                        
                        ModernTerminalType = transaction.MTerminalType.ToString(),
                        FromJob =true
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.IpgReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Ipg, result.RsCode.ToString(), transaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new IpgReverseResult
                        {
                            trackingNumber = reqTrxId,
                            amount = transaction.Amount,
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.IPGInstallmentPaymentReverse
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - IpgRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - IpgRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private string GetTrackingNumByTrxId(string reqTrxId)
        {
            return reqTrxId.SplitString("-")[1].Substring(1);
        }

        private static long ConvertStringDateToTotalMilliseconds(string srtTransactionDate)
        {
            DateTime.TryParse(srtTransactionDate, out DateTime ipgTransactionDate);
            DateTime sourceDate = new DateTime(1970, 1, 1);
            TimeSpan span = ipgTransactionDate - sourceDate;
            return (long)span.TotalMilliseconds;
        }
    }
}
