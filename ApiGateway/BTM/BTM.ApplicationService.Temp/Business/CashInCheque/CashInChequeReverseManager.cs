using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business.CashInCheque
{
    internal class CashInChequeReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public TransactionKind TransactionKind => TransactionKind.CashInCheque;


        public CashInChequeReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
            _logger.LogInformation($@"CashInReverse:CashInChequeReverseManager-DoReverseVer02-Step : Start");
            var revResult = new DoReverseResult(TransactionKind.CashInCheque);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CashInChequeRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.CashInChequeTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId && w.TransactionType == TransactionKind.CashInCheque);
                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - CashInChequeRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - CashInChequeRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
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

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.CashInChequeReverseUrl, _options.Esb.ApiKey);
                    var resultData = JsonConvert.DeserializeObject<CancelCashInChequeResultData>(result?.ResultData.ToSafeString());

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.CashInCheque, result.RsCode.ToString(), transaction.InsertDate);

                    _logger.LogInformation($@"CashInReverse:CashInChequeReverseManager-DoReverseVer02-Step : Return serviceCallValidate = {serviceCallValidate.ToSafeJson}");
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new CashInChequeReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.CashInChequeReverse,
                            ReferenceNumber = resultData.ReferenceNumber
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CashInChequeRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CashInChequeRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private class CancelCashInChequeResultData
        {
            public string ReferenceNumber { get; set; }

            public long? Count { get; set; }

            public string Ott { get; set; }
        }
    }
}