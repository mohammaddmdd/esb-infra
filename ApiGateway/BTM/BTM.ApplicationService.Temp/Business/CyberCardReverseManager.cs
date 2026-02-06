using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;
using BTM.Domain.CyberCardTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class CyberCardReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.CyberCard;
        
        public CyberCardReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, CyberCardTransaction newTrx, CyberCardTransaction originalTrx, string referenceNumber, DateTime transactionDate)
        {
            _logger.LogInformation($"RId- {reqId} - Try to CyberCardReverse ByTid:{trxId}");
            var trxDate = transactionDate.Date.GetShamsiDateString().AddSlashToDateString();

            var queryStrings = new Dictionary<string, string>
            {
                { "serviceName","cancelIssueCyberCard"},
                { "refrenceNumber",referenceNumber},
                { "trxDate",trxDate}
            };
            var response = await _reverseHandler.SendCmsReverseRequest(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), queryStrings);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, CyberCardTransaction newTrx, CyberCardTransaction originalTrx)
        {
            bool revResult = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<ResponseVO>();
                    newTrx.ErrorCode = responseModel.RsCode + "-" + responseModel.InputData;
                    newTrx.Message = responseModel.Message;
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.CyberCard, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }
            _logger.LogInformation($"RId- {reqId} - CyberCardReverse Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private CyberCardTransaction GetDbModel(CyberCardTransaction transaction)
        {
            var copy = new CyberCardTransaction()
            {
                BaseDateTime = transaction.BaseDateTime,
                CreateDateTime = transaction.CreateDateTime,
                ErrorCode = transaction.ErrorCode,
                FlowIndex = transaction.FlowIndex,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                Transaction = transaction.Transaction,
                TransactionId = transaction.TransactionId,
                ReferenceNumber = transaction.ReferenceNumber,
                TransactionType = TransactionKind.CyberCardReverse
            };
            return copy;
        }

        #endregion


        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.CyberCard);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CyberCardReverse.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var cyberCardTransaction = dc.CyberCardTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (cyberCardTransaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - CyberCardReverse.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!cyberCardTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != cyberCardTransaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - CyberCardReverse.V02 OriginalTrxUnSuccess SkipRev RsCode:{cyberCardTransaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(cyberCardTransaction);

                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, cyberCardTransaction, cyberCardTransaction.ReferenceNumber, cyberCardTransaction.Transaction.InsertDate);

                    newTrx.InsertDate = DateTime.Now;
                    revResult.Message = newTrx.Message;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? CyberCardReverseResult.Set(newTrx) : null;
                    await dc.CyberCardTransaction.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CyberCardReverse.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CyberCardReverse.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}
