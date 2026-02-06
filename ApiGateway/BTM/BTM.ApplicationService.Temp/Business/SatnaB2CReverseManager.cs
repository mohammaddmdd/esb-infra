using Apache.NMS;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.RequestModels;
using BTM.Domain.SatnaB2CTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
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
    public class SatnaB2CReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly QueueConfiguration _queueConfiguration;
        private readonly IQueueRequestHandler _queueRequestHandler;
        public TransactionKind TransactionKind => TransactionKind.SatnaB2C;

        public SatnaB2CReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall,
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

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, SatnaB2CTransaction newTrx, SatnaB2CTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to SatnaB2CRev ByTid:{trxId}");

            var metaData = originalTrx.MetaData?
                .ToSafeString()
                .DecryptText(_options.Esb.SymmetricKey)?
                .JsonDeserialize<MetaData>();

            if (!string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                metaData.AccessToken = token;
            }

            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), "reverse-b2c-message",
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), originalTrx.Branch, metaData);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, SatnaB2CTransaction newTrx, SatnaB2CTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<SatnaB2CGeneralVO>();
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.SatnaB2C, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaB2CCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private SatnaB2CTransaction GetDbModel(SatnaB2CTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new SatnaB2CTransaction
            {
                TransactionType = TransactionKind.SatnaB2CReverse,
                Amount = transaction.Amount,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                UserReferenceNumber = transaction.UserReferenceNumber,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                TransactionChannel = transaction.TransactionChannel,
                RecieverNameOrCompanyType = transaction.RecieverNameOrCompanyType,
                Status = transaction.Status,
                ReferenceNumber = transaction.ReferenceNumber,
                DestinationIban = transaction.DestinationIban,
                DetailType = transaction.DetailType,
                RecieverFamilyNameOrCompanyName = transaction.RecieverFamilyNameOrCompanyName,
                RecieverNationalCode = transaction.RecieverNationalCode,
                SourceAccount = transaction.SourceAccount,
                InstructionId = transaction.InstructionId,
                TransactionCode = transaction.TransactionCode,
                Branch = transaction.Branch
            };
        }


        private async Task SendToSatna(string reqId, bool? forceReverse, DoReverseResult revResult, SatnaB2CTransaction originalTrx, SatnaB2CTransaction newTrx, string token = null)
        {
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to NewSatnaB2CRev ByTid:{originalTrx.TransactionId}");
                newTrx.IsNewSatna = true;
                var metaData = originalTrx.MetaData?
              .ToSafeString()
              .DecryptText(_options.Esb.SymmetricKey)?
              .JsonDeserialize<MetaData>();
                if (!string.IsNullOrEmpty(token))
                {
                    _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                    metaData.AccessToken = token;
                }

                if (!string.IsNullOrEmpty(metaData.AccessToken))
                    _logger.LogInformation($@"Request sent with accessToken : {metaData.AccessToken}");



                var queueRequest = ExternalQueueRequestModel.Create(
                                                   originalTrx.RequestId,
                                                   "ReverseB2CMessage",
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.QueueUri,
                                                   SatnaReverseRequest.Create(originalTrx.TransactionId, forceReverse, metaData.AccessToken,"B2C").ToSafeJson(),
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.RequestQueue,
                                                   $"{Core.Business.Mediator.ExtensionMethods.GetCorrelationIdFirsPart(_queueConfiguration.EnableMultiWorkerProcess)}-ReverseB2CSatna",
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
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.B2CReverse, resultData.RsCode.ToString(), originalTrx.InsertDate);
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
                _logger.LogError(ex, $"RId- {reqId} - NewSatnaB2CRev.V02 Tid:{originalTrx.TransactionId} - RTid:{newTrx.RequestId} - " + ex.Message);
            }
        }


        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to SatnaB2CRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var satnaB2CTransactions = dc.SatnaB2CTransactions.Where(a => a.TransactionId == trxId);

                    if (!satnaB2CTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (satnaB2CTransactions.Any(a => a.TransactionType == TransactionKind.SatnaB2CReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V01 already rev Tid:{trxId}");
                        return (satnaB2CTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.SatnaB2CReverse && a.IsSuccess), true);
                    }

                    var originalTrx = satnaB2CTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.SatnaB2C);
                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.SatnaB2CTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaB2CRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.SatnaB2C);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to SatnaB2CRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                await using var dc = new TransactionsContext();
                var originalTrx = dc.SatnaB2CTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                if (originalTrx == null)
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V02 notExist Tid:{trxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{originalTrx.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(originalTrx);


                if(originalTrx.IsNewSatna.HasValue && originalTrx.IsNewSatna.ToSafeBool())
                    await SendToSatna(reqId,forceReverse,revResult,originalTrx,newTrx,token);
                else
                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);


                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ? SatnaB2CReverseResult.Set(newTrx) : null;
                await dc.SatnaB2CTransactions.AddAsync(newTrx);
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaB2CRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaB2CRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
