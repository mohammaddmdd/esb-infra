using BTM.Domain.PodIssueDocumentTransaction;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{
    public class PodIssueDocumentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.PodIssueDocument;

        public PodIssueDocumentReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
                _logger.LogInformation($"RId- {reqId} - Try to PodIssueDocumentRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var podIssueDocumentTransactions = dc.PodIssueDocumentTransaction.Where(a => a.TransactionId == trxId);

                    if (!podIssueDocumentTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (podIssueDocumentTransactions.Any(a => a.TransactionType == TransactionKind.PodIssueDocumentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V01 already rev Tid:{trxId}");
                        return (podIssueDocumentTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PodIssueDocumentReverse && a.IsSuccess), true);
                    }

                    var transaction = podIssueDocumentTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PodIssueDocument);
                    if (transaction != null)
                    {
                        var reqObj = new
                        {
                            TransactionNumber = transaction.TransactionNumber,
                            TransactionId = reqTrxId,
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodIssueDocumentReverseUrl, _options.Esb.ApiKey);
                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodIssueDocument, result.RsCode.ToString(), transaction.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;


                        if (revResult.IsSuccess)
                            revResult.ReverseObj = new PodIssueDocumentTransaction
                            {
                                TransactionId = transaction.TransactionId
                            };
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PodIssueDocumentRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.PodIssueDocument);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PodIssueDocumentRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.PodIssueDocumentTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var reqObj = new
                    {
                        TransactionNumber = transaction.TransactionNumber,
                        TransactionId = trxId,
                        RequestTransactionId = reqTrxId,
                        SourceDepositNumber = transaction.SourceDepositNumber,
                        Amount = transaction.Amount,
                        WorkingDate = transaction.WorkingDate,
                        TransactionTypeCodes = transaction.TransactionTypeCodes,
                        MerchantBankId = transaction.MerchantBankId,
                        Terminal = transaction.Terminal,
                        BranchCode = transaction.BranchCode,
                        Description = transaction.Description,
                        SourceDocumentItemDescription = transaction.SourceDocumentItemDescription,
                        DestinationDocumentItemDescription = transaction.DestinationDocumentItemDescription,
                        LocalTransactionDate = transaction.LocalTransactionDate,
                        LocalTransactionTime = transaction.LocalTransactionTime,
                        CardNumber = transaction.CardNumber,
                        DestinationDepositNumber = transaction.DestinationDepositNumber,
                    }.ToSafeJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodIssueDocumentReverseUrl, _options.Esb.ApiKey);
                    var resultData = JsonConvert.DeserializeObject<PodIssueDocumentResultData>(result?.ResultData.ToSafeString());

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodIssueDocument, result.RsCode.ToString(), transaction.InsertDate);

                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new PodIssueDocumentReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.PodIssueDocumentReverse,
                            TransactionCode = transaction.TransactionNumber,
                            TransactionCodeReversed = resultData?.Result?.FirstOrDefault()?.TransactionNumber
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PodIssueDocumentRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PodIssueDocumentRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private class PodIssueDocumentResultData
        {
            public List<PodIssueDocumentItem> Result { get; set; }
        }

        private class PodIssueDocumentItem
        {
            public string TransactionNumber { get; set; }
        }
    }
}