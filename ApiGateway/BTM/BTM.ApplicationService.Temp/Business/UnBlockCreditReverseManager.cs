using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{
    public class UnBlockCreditReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public TransactionKind TransactionKind => TransactionKind.UnBlockCredit;

        public UnBlockCreditReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
            var revResult = new DoReverseResult(TransactionKind.UnBlockCredit);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to UnBlockCreditRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.BlockCreditTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId && w.TransactionType == TransactionKind.UnBlockCredit);
                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - UnBlockCreditRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - UnBlockCreditRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var reqObj = new
                    {
                        TransactionId = trxId,
                        RequestTransactionId = reqTrxId,
                        transaction.Amount,
                        transaction.InsertDate,
                        transaction.HashCode
                    }.ToSafeJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.UnBlockCreditReverseUrl, _options.Esb.ApiKey);
                    var resultData = JsonConvert.DeserializeObject<CancelUnBlockCreditResultData>(result?.ResultData.ToSafeString());

                    _logger.LogInformation($"RId- {reqId} - UnBlockCreditRev-Options-ReverseUrl: {_options.Esb.UnBlockCreditReverseUrl}");
                    _logger.LogInformation($"RId- {reqId} - UnBlockCreditRev-Options-ReverseJobInfo: {_options.Job.ReverseJobInfo.UnBlockCredit.ToSafeJson()}");

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.UnBlockCredit, result.RsCode.ToString(), transaction.InsertDate);

                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new UnBlockCreditReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.ReverseUnBlockCredit,
                            ReferenceNumber = resultData.ReferenceNumber
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - UnBlockCreditRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - UnBlockCreditRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private class CancelUnBlockCreditResultData
        {
            public string ReferenceNumber { get; set; }

            public long? Count { get; set; }

            public string Ott { get; set; }
        }
    }
}
