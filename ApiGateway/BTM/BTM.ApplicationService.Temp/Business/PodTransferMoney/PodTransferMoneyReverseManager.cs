using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business.PodTransferMoney
{
    internal class PodTransferMoneyReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public TransactionKind TransactionKind => TransactionKind.PodTransferMoney;

        public PodTransferMoneyReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
            var revResult = new DoReverseResult(TransactionKind.PodTransferMoney);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PodTransferMoneyRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.PodTransferMoneyTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PodTransferMoneyRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PodTransferMoneyRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var transactionKind = transaction.TransactionType == TransactionKind.PodTransferMoney ? TransactionKind.PodTransferMoneyReverse : TransactionKind.PodTransferMoneyV2Reverse;

                    _logger.LogInformation($"PodTransferMoneyReverseManager.DoReverseVer02 => TransactionKind: {transactionKind}");

                    var reqObj = new
                    {
                        transaction.UserId,
                        TransactionId = trxId,
                        RequestTransactionId = reqTrxId,
                        transaction.SrcUserId,
                        transaction.Amount,
                        transaction.ToolCode,
                        transaction.ToolId,
                        transaction.Description,
                        transaction.ToolCodeType,
                        transaction.SrcDepositNumber,
                        transaction.SrcToolCode,
                        transaction.SrcToolId,
                        transaction.DetailType,
                        transaction.PaymentId,
                        transaction.InsertDate,
                        TransactionType = transactionKind
                    }.ToSafeJson();

                    _logger.LogInformation($"PodTransferMoneyReverseManager.DoReverseVer02 => ReqObj: {reqObj}");

                    EsbResponse result = null;
                    BaseServiceCallResponse serviceCallValidate = null;
                    CancelPodTransferMoneyResultData resultData = null;
                    if (transaction.TransactionType == TransactionKind.PodTransferMoney)
                    {
                        _logger.LogInformation($"RId- {reqId} - ****PodTransferMoneyRev.V02**** RTid:{reqTrxId} transaction.TransactionType:{transaction.TransactionType}");

                        _logger.LogInformation($"RId- {reqId} - PodTransferMoneyRev-Options-ReverseUrl: {_options.Esb.PodTransferMoneyReverseUrl}");
                        _logger.LogInformation($"RId- {reqId} -  PodTransferMoneyRev-Options-ReverseJobInfo: {_options.Job.ReverseJobInfo.PodTransferMoney.ToSafeJson()}");

                        result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodTransferMoneyReverseUrl, _options.Esb.ApiKey);
                        resultData = JsonConvert.DeserializeObject<CancelPodTransferMoneyResultData>(result?.ResultData.ToSafeString());
                        serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodTransferMoney, result.RsCode.ToString(), transaction.InsertDate);
                    }
                    else if (transaction.TransactionType == TransactionKind.PodTransferMoneyV2)
                    {
                        _logger.LogInformation($"RId- {reqId} - ****PodTransferMoneyV2.V02**** RTid:{reqTrxId} transaction.TransactionType:{transaction.TransactionType}");

                        _logger.LogInformation($"RId- {reqId} - PodTransferMoneyRev-Options-ReverseUrlV2: {_options.Esb.PodTransferMoneyV2ReverseUrl}");
                        _logger.LogInformation($"RId- {reqId} - PodTransferMoneyRev-Options-ReverseJobInfoV2: {_options.Job.ReverseJobInfo.PodTransferMoneyV2.ToSafeJson()}");

                        result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodTransferMoneyV2ReverseUrl, _options.Esb.ApiKey);
                        resultData = JsonConvert.DeserializeObject<CancelPodTransferMoneyResultData>(result?.ResultData.ToSafeString());
                        serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodTransferMoneyV2, result.RsCode.ToString(), transaction.InsertDate);
                    }

                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new PodTransferMoneyReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = transactionKind,
                            ReferenceNumber = resultData.ReferenceNumber
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PodTransferMoneyRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PodTransferMoneyRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private class CancelPodTransferMoneyResultData
        {
            public string ReferenceNumber { get; set; }

            public long? Count { get; set; }

            public string Ott { get; set; }
        }
    }
}