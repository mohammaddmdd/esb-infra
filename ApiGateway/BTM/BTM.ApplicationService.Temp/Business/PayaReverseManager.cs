using Apache.NMS;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.RequestModels;
using BTM.ApplicationService.Temp.ResponseModels;
using BTM.Domain.PayaTransactions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class PayaReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly IQueueRequestHandler _queueRequestHandler;
        public TransactionKind TransactionKind => TransactionKind.Paya;
        private readonly QueueConfiguration _queueConfig;

        public PayaReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall, IQueueRequestHandler queueRequestHandler, QueueConfiguration queueConfig)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
            _queueRequestHandler = queueRequestHandler;
            _queueConfig = queueConfig;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, PayaTransaction dbInsertModel, PayaTransaction dbModel, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to PayaRev ByTid:{trxId}");
            var metaData = dbModel.MetaData?
                .ToSafeString()
                .DecryptText(_options.Esb.SymmetricKey)?
                .JsonDeserialize<MetaData>();
            if (!string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                metaData.AccessToken = token;
            }
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(dbModel.RequestZone, dbModel.DestinationZone), "reverse-ct-request",
                _options.Core.Url.GetEndPointAddress(dbModel.EndPointAddress, _options.UseDbHost), dbModel.Branch, metaData);
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, PayaTransaction dbInsertModel, PayaTransaction dbModel)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => serializedResult = await response.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                    switch (serializedResult)
                    {
                        case ResponseModel model:
                            {
                                var tranMoneyReturn = model.TransferMoneyReturnVOList?.FirstOrDefault();
                                dbInsertModel.ErrorCode = tranMoneyReturn?.RsCode;
                                dbInsertModel.Message = tranMoneyReturn?.ErrorMessage;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                dbInsertModel.ErrorCode = generalModel.rsCode;
                                dbInsertModel.Message = generalModel.errorMessage;
                                break;
                            }
                        default: break;
                    }
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Paya, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PayaCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private PayaTransaction GetDbModel(PayaTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new PayaTransaction
            {
                TransactionCode = transaction.TransactionCode,
                TransactionType = TransactionKind.PayaReverse,
                SourceDepositNumber = transaction.SourceDepositNumber,
                AccountType = transaction.AccountType,
                Amount = transaction.Amount,
                CustomerNumber = transaction.CustomerNumber,
                DepositIBAN = transaction.DepositIBAN,
                DestAccount = transaction.DestAccount,
                DestinationIBAN = transaction.DestinationIBAN,
                FullName = transaction.FullName,
                NationalCode = transaction.NationalCode,
                SpecialNumber = transaction.SpecialNumber,
                EndToEndId = transaction.EndToEndId,
                TransferMoneyBillNumber = transaction.TransferMoneyBillNumber,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                ShaparakTrackingNumber = transaction.ShaparakTrackingNumber,
                ShaparakReferenceNumber = transaction.ShaparakReferenceNumber,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                IsAutoVerify = transaction.IsAutoVerify,
                BaseDateTime = transaction.BaseDateTime,
                IsDirectVerify = transaction.IsDirectVerify,
                Branch = transaction.Branch,
                MetaData = transaction.MetaData,
                IsNewPaya = transaction.IsNewPaya
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PayaRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var payaTransactions = dc.PayaTransactions.Where(a => a.TransactionId == trxId);

                    if (!payaTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (payaTransactions.Any(a => a.TransactionType == TransactionKind.PayaReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V01 already rev Tid:{trxId}");
                        return (payaTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PayaReverse && a.IsSuccess), true);
                    }

                    var originalTrx = payaTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.Paya);

                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.PayaTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PayaRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PayaRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.Paya);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PayaRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var originalTrx = dc.PayaTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (originalTrx == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V02 OriginalTrxUnSuccess SkipRev RsCode: {originalTrx.RsCode} - Tid: {trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(originalTrx);

                    var checkIsNewPaya = _options.Esb.CheckIsNewPaya;
                    _logger.LogInformation($"RId- {reqId} - CheckIsNewPayaValue:{checkIsNewPaya}");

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

                    if ((originalTrx.IsNewPaya == null || originalTrx.IsNewPaya == false) && checkIsNewPaya)
                    {
                        _logger.LogInformation($"RId- {reqId} - Try to PayaRev.V02 Tid:{trxId} - RTid:{reqTrxId}");
                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);
                    }
                    else if (!checkIsNewPaya || originalTrx.IsNewPaya.ToSafeBool() == true)
                    {
                        _logger.LogInformation($"RId- {reqId} - Try to NewPayaRev.V02 Tid:{trxId} - RTid:{reqTrxId}");
                        await SendToDataCapture(reqId, forceReverse, revResult, originalTrx, newTrx,token);
                    }

                    revResult.Message = newTrx.Message;
                    newTrx.InsertDate = DateTime.Now;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? PayaReverseResult.Set(newTrx) : null;
                    await dc.PayaTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PayaRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PayaRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        private async Task SendToDataCapture(string reqId, bool? forceReverse, DoReverseResult revResult, PayaTransaction originalTrx, PayaTransaction newTrx,string token = null)
        {
            try
            {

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
                                                   "BtmSendToDcReverseCt",
                                                   _options.ExternalQueueConfig.BtmSendToDcReversePaya.QueueUri,
                                                   ReversePayaRequest.Create(originalTrx.TransactionId, forceReverse,metaData.AccessToken).ToSafeJson(),
                                                   _options.ExternalQueueConfig.BtmSendToDcReversePaya.RequestQueue,
                                                   $"{Core.Business.Mediator.ExtensionMethods.GetCorrelationIdFirsPart(_queueConfig.EnableMultiWorkerProcess)}-ReversePaya",
                                                   false,
                                                  TimeSpan.FromMilliseconds(_options.DispatcherOptions.RequestTimeout),
                                                   true,
                                                   QueueRequestReadWrite.TextMessage,
                                                   AcknowledgementMode.ClientAcknowledge,
                                                   _options.ExternalQueueConfig.BtmSendToDcReversePaya.QueueUserName,
                                                   _options.ExternalQueueConfig.BtmSendToDcReversePaya.QueuePassWord,
                                                   consumerConcurrentCount: _options.ExternalQueueConfig.BtmSendToDcReversePaya.ConsumerCount,
                                                   sendNmsReplyTo: true);

                queueRequest.properties = new();
                queueRequest.properties.Add(new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", reqId));

                var response = await _queueRequestHandler.ProcessQueueRequest(ExternalRequestModel.SetFromBTM(queueRequest, originalTrx.RequestId, true));
                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(response.Content))
                {
                    var resultData = response.Content.JsonDeserialize<EsbResponse>();
                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.AchCancelPaya, resultData.RsCode.ToString(), originalTrx.InsertDate);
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
                _logger.LogError(ex, $"RId- {reqId} - NewPayaRev.V02 Tid:{originalTrx.TransactionId} - RTid:{newTrx.RequestId} - " + ex.Message);
            }
        }
    }
}
