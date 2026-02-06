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
    public class ChargeCardReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.ChargeCard;


        public ChargeCardReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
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
            var revResult = new DoReverseResult(TransactionKind.ChargeCard);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChargeCardRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var chargeCardTransaction = dc.ChargeCardTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (chargeCardTransaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeCardRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!chargeCardTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != chargeCardTransaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChargeCardRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{chargeCardTransaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var reqObj = new
                    {
                        TransactionId = reqTrxId
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(chargeCardTransaction.Transaction.EsbRequestZone), _options.Esb.ChargeCardPaymentReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.ChargeCard, result.RsCode.ToString(), chargeCardTransaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new ChargeCardPaymentReverseResult
                        {
                            CardAmount = chargeCardTransaction.CardAmount,
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.ChargeCardReverse
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ChargeCardRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ChargeCardRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
