using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.TransferCards;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class TransferCardReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.PayOrder;

        public TransferCardReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
                _logger.LogInformation($"RId- {reqId} - Try to TransferCardRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.TransferCardTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - TransferCardRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.PayOrderReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - TransferCardRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.PayOrderReverse && a.IsSuccess), true);
                    }

                    var originalTrx = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.PayOrder);
                    if (originalTrx != null)
                    {
                        var reqObj = new
                        {
                            TransactionId = reqTrxId,
                            originalTrx.Amount
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(originalTrx.Transaction.EsbRequestZone), _options.Esb.TransferCardReverseUrl, _options.Esb.ApiKey);
                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.TransferCard, result.RsCode.ToString(), originalTrx.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = new TransferCardTransaction
                            {
                                TransactionType = TransactionKind.PayOrderReverse,
                                InsertDate = DateTime.Now,
                                Amount = originalTrx.Amount,
                                TerminalType = originalTrx.TerminalType,
                                RequestZone = originalTrx.RequestZone,
                                DestinationZone = originalTrx.DestinationZone,
                                CreateDateTime = originalTrx.CreateDateTime,
                                RegistrationDate = originalTrx.RegistrationDate,
                                TransactionDate = originalTrx.TransactionDate,
                                TransactionId = originalTrx.TransactionId,
                                MerchantId = originalTrx.MerchantId,
                                ApprovalCode = originalTrx.ApprovalCode,
                                AdditionalResponseData = originalTrx.AdditionalResponseData,
                                AutoVerify = originalTrx.AutoVerify,
                                CardHolderName = originalTrx.CardHolderName,
                                EncryptDestinationPAN = originalTrx.EncryptDestinationPAN,
                                EncryptSourcePAN = originalTrx.EncryptSourcePAN,
                                HashDestinationPAN = originalTrx.HashDestinationPAN,
                                HashSourcePAN = originalTrx.HashSourcePAN,
                                MaskDestinationPAN = originalTrx.MaskDestinationPAN,
                                MaskSourcePAN = originalTrx.MaskSourcePAN,
                                IsShaparak = originalTrx.IsShaparak,
                                ReferenceNumber = originalTrx.ReferenceNumber,
                                SecurityControl = originalTrx.SecurityControl,
                                SeqNumber = originalTrx.SeqNumber,
                                ShaparakTID = originalTrx.ShaparakTID,
                                ClientIp = originalTrx.ClientIp,
                                SpecialNumber = originalTrx.SpecialNumber,
                                TermId = originalTrx.TermId,
                                SecurityFactor = originalTrx.SecurityFactor,
                                SourceBin = originalTrx.SourceBin,
                                RsCode = revResult.IsSuccess ? 1 : 0,
                                IsSuccess = revResult.IsSuccess
                            };
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - TransferCardRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - TransferCardRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - TransferCardRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.PayOrder);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to TransferCardRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.TransferCardTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - TransferCardRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - TransferCardRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var reqObj = new
                    {
                        TransactionId = reqTrxId,
                        transaction.Amount
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.TransferCardReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.TransferCard, result.RsCode.ToString(), transaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new TransferCardReverseResult
                        {
                            trackingNumber = transaction.IsShaparak ? GetTrackingNumByTrxId(reqTrxId) : reqTrxId,
                            amount = transaction.Amount,
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.PayOrderReverse
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - TransferCardRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - TransferCardRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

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
