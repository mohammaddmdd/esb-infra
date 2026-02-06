using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business.CashOutCheque
{
    internal class CashOutChequeReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public TransactionKind TransactionKind => TransactionKind.CashOutCheque;

        public CashOutChequeReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
            var revResult = new DoReverseResult(TransactionKind.CashOutCheque);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CashOutChequeRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.CashInChequeTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId && w.TransactionType == TransactionKind.CashOutCheque);
                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - CashOutChequeRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - CashOutChequeRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var reqObj = new
                    {
                        TransactionId = trxId,
                        RequestTransactionId = reqTrxId,
                        transaction.DestinationIban,
                        transaction.SourceIban,
                        transaction.Amount,
                        transaction.SayadId,
                        transaction.InsertDate,
                        transaction.CashType
                    }.ToSafeJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.CashOutChequeReverseUrl, _options.Esb.ApiKey);
                    var resultData = JsonConvert.DeserializeObject<CancelCashOutChequeResultData>(result?.ResultData.ToSafeString());

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.CashOutCheque, result.RsCode.ToString(), transaction.InsertDate);

                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new CashOutChequeReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.CashOutChequeReverse,
                            ReferenceNumber = resultData.ReferenceNumber
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CashOutChequeRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CashOutChequeRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private class CancelCashOutChequeResultData
        {
            public string ReferenceNumber { get; set; }

            public long? Count { get; set; }

            public string Ott { get; set; }
        }
    }
}