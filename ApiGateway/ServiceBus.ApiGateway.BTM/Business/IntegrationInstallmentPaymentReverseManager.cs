using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.Models;
using InstallmentVO = ServiceBus.ApiGateway.BTM.DomainModels.InstallmentVO;
using InstallmentPaymentVO = ServiceBus.ApiGateway.BTM.DomainModels.InstallmentPaymentVO;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class IntegrationInstallmentPaymentReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public IntegrationInstallmentPaymentReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }
        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            throw new NotImplementedException();
        }
        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.IntegrationInstallmentPaymentReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to IntegrationInstallmentPaymentReverse Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.InstallmentPaymentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - IntegrationInstallmentPaymentReverse notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - IntegrationInstallmentPaymentReverse OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var requestObj = new
                    {
                        TransactionId = reqTrxId,
                        transaction.FileNumber
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, requestObj, transaction.RequestZone, _options.Esb.IntegrationInstallmentPaymentReverseUrl, _options.Esb.ApiKey);
                    revResult.Message = result.Message;
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.TransferCard, result.RsCode.ToString(), transaction.InsertDate);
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
