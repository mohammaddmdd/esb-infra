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
    internal class PodShaparakIssueDocumentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.PodShaparakIssueDocument;

        public PodShaparakIssueDocumentReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            return (null, false);
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.PodShaparakIssueDocument);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PodShaparakIssueDocumentRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.PodIssueDocumentTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PodShaparakIssueDocumentRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PodShaparakIssueDocumentRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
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
                        TransactionType = transaction.IssueDocumentTransactionType,
                        InsertDate = transaction.InsertDate

                    }.ToSafeJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodShaparakIssueDocumentReverseUrl, _options.Esb.ApiKey);
                    var resultData = JsonConvert.DeserializeObject<PodShaparakIssueDocumentResultData>(result?.ResultData.ToSafeString());

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodShaparakIssueDocument, result.RsCode.ToString(), transaction.InsertDate);

                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new PodShaparakIssueDocumentReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.PodShaparakIssueDocumentReverse,
                            TransactionCode = transaction.TransactionNumber,
                            TransactionCodeReversed = resultData?.Result?.FirstOrDefault()?.TransactionNumber
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PodShaparakIssueDocumentRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PodShaparakIssueDocumentRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private class PodShaparakIssueDocumentResultData
        {
            public List<PodShaparakIssueDocumentItem> Result { get; set; }
        }

        private class PodShaparakIssueDocumentItem
        {
            public string TransactionNumber { get; set; }
        }
    }
}
