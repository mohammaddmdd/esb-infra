using Apache.NMS;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.RequestModels;
using BTM.Domain.SatnaB2BTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class SatnaB2BReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly QueueConfiguration _queueConfiguration;
        private readonly IQueueRequestHandler _queueRequestHandler;
        public TransactionKind TransactionKind => TransactionKind.SatnaB2B;

        public SatnaB2BReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall,
             QueueConfiguration queueConfiguration, IQueueRequestHandler queueRequestHandler)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
            _queueConfiguration = queueConfiguration;
            _queueRequestHandler = queueRequestHandler;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, SatnaB2BTransaction newTrx, SatnaB2BTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to SatnaB2BRev ByTid:{trxId}");
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), "reverse-b2b-message",
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), originalTrx.Branch);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, SatnaB2BTransaction newTrx, SatnaB2BTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<SatnaB2BGeneralVO>();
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.SatnaB2B, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaB2BCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private SatnaB2BTransaction GetDbModel(SatnaB2BTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new SatnaB2BTransaction
            {
                TransactionType = TransactionKind.SatnaB2BReverse,
                Amount = transaction.Amount,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                MoneySourceAccount = transaction.MoneySourceAccount,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                DestBankCode = transaction.DestBankCode,
                ReferenceNumber = transaction.ReferenceNumber,
                TransactionNumber = transaction.TransactionNumber,
                ErrorCode = transaction.ErrorCode,
                TransactionCode = transaction.TransactionCode,
                Branch = transaction.Branch
            };
        }

        private async Task SendToSatna(string reqId, bool? forceReverse, DoReverseResult revResult, SatnaB2BTransaction originalTrx, SatnaB2BTransaction newTrx, string token = null)
        {
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to NewSatnaB2BRev ByTid:{originalTrx.TransactionId}");
                newTrx.IsNewSatna = true;

                MetaData metaData = new MetaData(); 
                if (!string.IsNullOrEmpty(metaData.AccessToken))
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");

                var queueRequest = ExternalQueueRequestModel.Create(
                                                   originalTrx.RequestId,
                                                   "ReversB2BMessage",
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.QueueUri,
                                                   SatnaReverseRequest.Create(originalTrx.TransactionId, forceReverse, metaData.AccessToken,"B2B").ToSafeJson(),
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.RequestQueue,
                                                   $"{ExtensionMethods.GetCorrelationIdFirsPart(_queueConfiguration.EnableMultiWorkerProcess)}-ReverseB2BSatna",
                                                   false,
                                                  TimeSpan.FromMilliseconds(_options.DispatcherOptions.RequestTimeout),
                                                   true,
                                                   QueueRequestReadWrite.TextMessage,
                                                   AcknowledgementMode.ClientAcknowledge,
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.QueueUserName,
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.QueuePassWord,
                                                   consumerConcurrentCount: _options.ExternalQueueConfig.BtmSendToSatnaReverse.ConsumerCount,
                                                   sendNmsReplyTo: true);

                queueRequest.properties =
                [
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", reqId),
                ];

                var response = await _queueRequestHandler.ProcessQueueRequest(ExternalRequestModel.SetFromBTM(queueRequest, originalTrx.RequestId, true));
                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(response.Content))
                {
                    var resultData = response.Content.JsonDeserialize<EsbResponse>();
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.B2BReverse, resultData.RsCode.ToString(), originalTrx.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    newTrx.RsCode = serviceCallValidate.RsCode;
                    newTrx.Message = resultData.Message;
                    return;
                }
                if ((int)HttpStatusCode.RequestTimeout == response.HttpStatusCode)
                {
                    revResult.IsSuccess = false;
                    revResult.RsCode = response.HttpStatusCode;
                    _logger.ManageDispatcherException($"QRes Message: {response.HttpStatusCode} => {(HttpStatusCode)response.HttpStatusCode}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - NewSatnaB2BRev.V02 Tid:{originalTrx.TransactionId} - RTid:{newTrx.RequestId} - " + ex.Message);
            }
        }

        #endregion

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.SatnaB2BReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to SatnaB2BRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                await using var dc = new TransactionsContext();
                var satnaB2BTransactions = dc.SatnaB2BTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                if (satnaB2BTransactions == null)
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaB2BRev.V02 notExist Tid:{trxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                if (!satnaB2BTransactions.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != satnaB2BTransactions.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaB2BRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{satnaB2BTransactions.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(satnaB2BTransactions);
                if (satnaB2BTransactions.IsNewSatna.HasValue && satnaB2BTransactions.IsNewSatna.ToSafeBool())
                    await SendToSatna(reqId, false, revResult, satnaB2BTransactions, newTrx, token);
                else
                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, satnaB2BTransactions);
                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ? SatnaB2BReverseResult.Set(newTrx) : null;
                await dc.SatnaB2BTransactions.AddAsync(newTrx);
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaB2BRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaB2BRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }


    }
}
