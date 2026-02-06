using Apache.NMS.ActiveMQ;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.BcpTopupTransactions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{
    

    public class ShopPurchaseWithFinancialReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessInquiryResponse _processInquiryServiceCall;
        public TransactionKind TransactionKind => TransactionKind.ShopTopUPCharge_inquiry;

        public ShopPurchaseWithFinancialReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessInquiryResponse processInquiryServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processInquiryServiceCall = processInquiryServiceCall;
        }
        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.ShopTopUPCharge_inquiry);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to InquiryCharge Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var bcpTopupTransaction = dc.BcpTopupTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (bcpTopupTransaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - InquiryCharge notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!bcpTopupTransaction.IsSuccess && _options.Job.ReverseJobInfo.ShopTopUPChargeReverse.UnSuccessTrxRsCodesNeedReverse.All(a => a != bcpTopupTransaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - InquiryCharge.V02 OriginalTrxUnSuccess SkipRev RsCode:{bcpTopupTransaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    
                   
                    var reqObj = new
                    {
                        ClientGuid = bcpTopupTransaction.Guid.Substring(6),
                        TransactionId = trxId,
                        TraceNo = bcpTopupTransaction.TraceNo,
                        ReferenceNo = bcpTopupTransaction.ReferenceNo,
                        AllowUpdateTranactionState = false,
                        TransactionKind = TransactionKind.ShopTopUPCharge_inquiryReverse

                    }.ToJson();

                   
                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(bcpTopupTransaction.Transaction.EsbRequestZone), _options.Esb.ShopTopUPChargeReverseUrl, _options.Esb.ApiKey);
                     
                    var responseBody = JsonConvert.DeserializeObject<ShopPurchaseWithFinancialReverseResult>(result?.ResultData.ToSafeString());
                    var serviceCallValidate = _processInquiryServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.ShopTopUPChargeReverse, result.RsCode.ToString());
                    revResult.InquiryState = serviceCallValidate.InquiryState;
                    revResult.Message = result.Message;
                    revResult.IsSuccess = revResult.InquiryState == InquiryState.Unknown? false: true;
                    revResult.ReverseResult = revResult.IsSuccess ?
                         ShopPurchaseWithFinancialReverseResult.Set(responseBody) : null;
                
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
