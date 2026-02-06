using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.CommissionTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;
using BTM.ApplicationService.Temp.Helpers;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class CommissionReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.Commission;

        public CommissionReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, CommissionTransaction newTrx, CommissionTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to CommissionRev ByTid: {trxId}");
            var metaData = dbModel.MetaData?
               .ToSafeString()
               .DecryptText(_options.Esb.SymmetricKey)?
               .JsonDeserialize<MetaData>();

            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(dbModel.RequestZone, dbModel.DestinationZone), "reverse-get-receive-or-reverse-commission-service",
                _options.Core.Url.GetEndPointAddress(dbModel.EndPointAddress, _options.UseDbHost), "", metaData);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, dbModel);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, CommissionTransaction newTrx, CommissionTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<ReceiveCommissionServiceVO>();
                    if (responseModel.ReverseDocumentNumbers != null)
                        newTrx.DocumentNumber = string.Join(",", responseModel.ReverseDocumentNumbers?.String);
                    newTrx.ErrorCode = responseModel.RsCode;
                    newTrx.Message = responseModel.ErrorMessage;
                    newTrx.TransactionCode = responseModel.TransactionCode;
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Commission, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CommissionCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private CommissionTransaction GetDbModel(CommissionTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new CommissionTransaction
            {
                TransactionType = TransactionKind.CommissionReverse,
                DocumentitemType = transaction.DocumentitemType,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                DocumentitemValue = transaction.DocumentitemValue,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                CommissionCode = transaction.CommissionCode,
                ReceiveOrReverse = transaction.ReceiveOrReverse,
                DocumentNumber = transaction.DocumentNumber,
                ErrorCode = transaction.ErrorCode,
                TransactionCode = transaction.TransactionCode,
                MetaData = transaction.MetaData
            };
        }

        #endregion

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.CommissionReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CommissionRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                await using var dc = new TransactionsContext();
                var commissionTransaction = dc.CommissionTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                if (commissionTransaction == null)
                {
                    _logger.LogInformation($"RId- {reqId} - CommissionRev.V02 notExist Tid:{trxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                if (!commissionTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != commissionTransaction.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - CommissionRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{commissionTransaction.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(commissionTransaction);

                revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, commissionTransaction);
                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ? CommissionReverseResult.Set(newTrx) : null;
                await dc.CommissionTransactions.AddAsync(newTrx);
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CommissionRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CommissionRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }


    }
}
