using Apache.NMS;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.RequestModels;
using BTM.Domain.SatnaTransactions;
using Microsoft.Extensions.Logging;
using Polly;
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
    public class SatnaReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly QueueConfiguration _queueConfiguration;
        private readonly IQueueRequestHandler _queueRequestHandler;

        public TransactionKind TransactionKind => TransactionKind.Satna;

        public SatnaReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall, QueueConfiguration queueConfiguration, IQueueRequestHandler queueRequestHandler)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
            _queueConfiguration = queueConfiguration;
            _queueRequestHandler = queueRequestHandler;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, SatnaTransaction newTrx, SatnaTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to SatnaRev ByTid:{trxId}");
            var metaData = originalTrx.MetaData?
                .ToSafeString()
                .DecryptText(_options.Esb.SymmetricKey)?
                .JsonDeserialize<MetaData>();

            if (!string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                metaData.AccessToken = token;
            }
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), "reverse-c2c-message",
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), originalTrx.Branch, metaData);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, SatnaTransaction newTrx, SatnaTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => serializedResult = await response.XmlDeserialize<SatnaGeneralVo>())
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                    switch (serializedResult)
                    {
                        case ResponseModel model:
                            {
                                var tranMoneyReturn = model.TransferMoneyReturnVOList?.FirstOrDefault();
                                newTrx.ErrorCode = tranMoneyReturn?.RsCode;
                                newTrx.Message = tranMoneyReturn?.ErrorMessage;
                                break;
                            }
                        case SatnaGeneralVo generalModel:
                            {
                                newTrx.ErrorCode = generalModel.rsCode;
                                newTrx.Message = generalModel.errorMessage;
                                break;
                            }
                        default: break;
                    }
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Satna, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private SatnaTransaction GetDbModel(SatnaTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new SatnaTransaction
            {
                TransactionCode = transaction.TransactionCode,
                TransactionType = TransactionKind.SatnaReverse,
                SourceDepositNumber = transaction.SourceDepositNumber,
                AccountType = transaction.AccountType,
                Amount = transaction.Amount,
                CustomerNumber = transaction.CustomerNumber,
                Date = transaction.Date,
                DepositIBAN = transaction.DepositIBAN,
                DestAccount = transaction.DestAccount,
                DestinationIBAN = transaction.DestinationIBAN,
                FullName = transaction.FullName,
                NationalCode = transaction.NationalCode,
                SpecialNumber = transaction.SpecialNumber,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                UserReferenceNumber = transaction.UserReferenceNumber,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                IsAutoVerify = transaction.IsAutoVerify,
                BaseDateTime = transaction.BaseDateTime,
                IsDirectVerify = transaction.IsDirectVerify,
                Branch = transaction.Branch,
                MetaData = transaction.MetaData,
                EndPointAddress = transaction.EndPointAddress,
            };
        }


        private async Task SendToSatna(string reqId, bool? forceReverse, DoReverseResult revResult, SatnaTransaction originalTrx, SatnaTransaction newTrx, string token = null)
        {
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to NewSatnaRev ByTid:{originalTrx.TransactionId}");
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
                                                   "ReverseC2CMessage",
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.QueueUri,
                                                   SatnaReverseRequest.Create(originalTrx.TransactionId, forceReverse, metaData.AccessToken,"C2C").ToSafeJson(),
                                                   _options.ExternalQueueConfig.BtmSendToSatnaReverse.RequestQueue,
                                                   $"{Core.Business.Mediator.ExtensionMethods.GetCorrelationIdFirsPart(_queueConfiguration.EnableMultiWorkerProcess)}-ReverseC2CSatna",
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
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.C2CReverse, resultData.RsCode.ToString(), originalTrx.InsertDate);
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
                _logger.LogError(ex, $"RId- {reqId} - NewSatnaRev.V02 Tid:{originalTrx.TransactionId} - RTid:{newTrx.RequestId} - " + ex.Message);
            }
        }


        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to SatnaRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.SatnaTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.SatnaReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.SatnaReverse && a.IsSuccess), true);
                    }

                    var originalTrx = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.Satna);
                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        if (string.IsNullOrEmpty(token))
                        {
                            var tran = dc.Transactions.FirstOrDefault(t => t.TransactionId == trxId);
                            if (!string.IsNullOrEmpty(tran.UserClaim))
                            {
                                if (tran.UserClaim.Trim(' ').StartsWith('['))
                                {
                                    token = tran.UserClaim.JsonDeserialize<List<UserClaimModel>>().FirstOrDefault()?.AccessToken;

                                }
                                else
                                {
                                    token = tran.UserClaim.JsonDeserialize<UserClaimModel>().AccessToken;
                                }

                                if (!string.IsNullOrEmpty(token))
                                {
                                    _logger.LogInformation($"RId- {reqId} - RequestSendWithAccessTokenFromUserClaim:{token.Substring(0, 15)}...");
                                }

                            }
                        }

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.SatnaTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.Satna);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to SatnaRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var originalTrx = dc.SatnaTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (originalTrx == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{originalTrx.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(originalTrx);
                    if (originalTrx.IsNewSatna.HasValue && originalTrx.IsNewSatna.ToSafeBool())
                        await SendToSatna(reqId, false, revResult, originalTrx, newTrx, token);
                    else
                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);

                    
                    revResult.Message = newTrx.Message;
                    newTrx.InsertDate = DateTime.Now;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? SatnaReverseResult.Set(newTrx) : null;
                    await dc.SatnaTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
