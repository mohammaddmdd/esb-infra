using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class CyberCardReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public CyberCardReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, CyberCardTransaction dbInsertModel, CyberCardTransaction dbModel, string referenceNumber, DateTime transactionDate)
        {
            _logger.LogInformation($"RId- {reqId} - Try to CyberCardReverse ByTid:{trxId}");
            var trxDate = transactionDate.Date.GetShamsiDateString().AddSlashToDateString();

            var queryStrings = new Dictionary<string, string>
            {
                { "serviceName","cancelIssueCyberCard"},
                { "refrenceNumber",referenceNumber},
                { "trxDate",trxDate}
            };
            var response = await _reverseHandler.SendCmsReverseRequest(reqId, reqTrxId, dbModel.RequestZone, queryStrings);
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, CyberCardTransaction dbInsertModel, CyberCardTransaction dbModel)
        {
            bool revResult = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<ResponseVO>();
                    dbInsertModel.ErrorCode = responseModel.RsCode + "-" + responseModel.InputData;
                    dbInsertModel.Message = responseModel.Message;
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.CyberCard, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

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
                Transaction = transaction.Transaction,
                TransactionId = transaction.TransactionId,
                ReferenceNumber = transaction.ReferenceNumber,
                TransactionType = TransactionKind.CyberCardReverse
            };
            return copy;
        }

        #endregion


        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.CyberCard);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CyberCardReverse.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.CyberCardTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - CyberCardReverse.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108; 
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - CyberCardReverse.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var reverseTransaction = GetDbModel(transaction);

                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, reverseTransaction, transaction, transaction.ReferenceNumber, transaction.Transaction.InsertDate);

                    reverseTransaction.InsertDate = DateTime.Now;
                    revResult.Message = reverseTransaction.Message;
                    reverseTransaction.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? CyberCardReverseResult.Set(reverseTransaction) : null;
                    await dc.CyberCardTransaction.AddAsync(reverseTransaction);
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

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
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
