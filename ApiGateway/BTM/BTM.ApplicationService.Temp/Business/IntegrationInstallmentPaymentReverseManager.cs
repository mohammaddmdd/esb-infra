using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class IntegrationInstallmentPaymentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.IntegrationInstallmentPayment;


        public IntegrationInstallmentPaymentReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }
        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }
        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.IntegrationInstallmentPaymentReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to IntegrationInstallmentPaymentReverse Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var installmentPaymentTransaction = dc.InstallmentPaymentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (installmentPaymentTransaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - IntegrationInstallmentPaymentReverse notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!installmentPaymentTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != installmentPaymentTransaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - IntegrationInstallmentPaymentReverse OriginalTrxUnSuccess SkipRev RsCode:{installmentPaymentTransaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var requestObj = new
                    {
                        TransactionId = reqTrxId,
                        installmentPaymentTransaction.FileNumber
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, requestObj, QueueExecutorZoneManager.Deserialize(installmentPaymentTransaction.Transaction.EsbRequestZone), _options.Esb.IntegrationInstallmentPaymentReverseUrl, _options.Esb.ApiKey);
                    revResult.Message = result.Message;
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.IntegrationInstallmentPayment, result.RsCode.ToString(), installmentPaymentTransaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;

                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - IntegrationInstallmentPaymentReverse Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - IntegrationInstallmentPaymentReverse RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

    }
}
