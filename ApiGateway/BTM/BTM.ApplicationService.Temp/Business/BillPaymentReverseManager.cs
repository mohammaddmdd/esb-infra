using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{
    public class BillPaymentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.BillPayment;

        public BillPaymentReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
            var revResult = new DoReverseResult(TransactionKind.BillPayment);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BillPayRev.V02 Tid: {trxId} - RTid: {reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var billPaymentTransactions = dc.BillPaymentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (billPaymentTransactions == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - BillPayRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!billPaymentTransactions.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != billPaymentTransactions.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - BillPayRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{billPaymentTransactions.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var reqObj = new
                    {
                        TransactionId = reqTrxId
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(billPaymentTransactions.Transaction.EsbRequestZone), _options.Esb.BillPaymentReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.BillPayment, result.RsCode.ToString(), billPaymentTransactions.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new BillPaymentReverseResult
                        {
                            Amount = billPaymentTransactions.Amount,
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.BillPaymentReverse
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - BillPayRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - BillPayRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
