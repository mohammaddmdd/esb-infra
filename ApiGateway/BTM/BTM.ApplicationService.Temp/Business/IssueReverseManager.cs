using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.IssueTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class IssueReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.IssueDocument;

        public IssueReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByBillSerial(string reqId, string trxId, IssueTransaction newTrx, IssueTransaction originalTrx)
        {
            var metaData = originalTrx?.MetaData?
                .ToSafeString()
                .DecryptText(_options.Esb.SymmetricKey)?
                .JsonDeserialize<MetaData>();

            var response = await _reverseHandler.SendReverseByBillSerial(reqId, originalTrx.BillSerialNumber, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone),
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), originalTrx.Branch, metaData);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, IssueTransaction newTrx, IssueTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to IssueTrxRev ByTrxCode Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

            bool revResult = false;

            if (string.IsNullOrEmpty(originalTrx.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
                originalTrx.TransactionCode = trxCodeResponse.TrxCode;
                newTrx.RsCode = trxCodeResponse.RsCode;
                newTrx.Message = trxCodeResponse.Message;
                newTrx.ErrorCode = trxCodeResponse.ErrorCode;
                if (!trxCodeResponse.IsSuccess)
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode RTid:{reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (!string.IsNullOrEmpty(originalTrx.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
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
                var response = await _reverseHandler.SendReverseByTrxCode(reqId, originalTrx.TransactionCode, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), originalTrx.Branch, metaData);
                revResult = CalcReverseResponse(reqId, trxId, response, newTrx);
            }

            _logger.LogInformation($"RId- {reqId} - IssueTrxRev ByTrxCode Tid:{trxId} - Rev: {revResult} trxCode: {originalTrx.TransactionCode}");

            return revResult;
        }

        private async Task<bool> DoReverseInSamsonite(string reqId, string trxId, string reqTrxId, IssueTransaction newTrx, IssueTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to IssueTrxRev InSamsonite Tid:{trxId} - trxCode:{originalTrx.TransactionId}");

            bool revResult = false;



            if (!string.IsNullOrEmpty(originalTrx.TransactionId) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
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

                var model = new { TransactionId = reqTrxId , BranchCode = originalTrx.Branch }.ToJson();

                var response = await _reverseHandler.SendReverseToEsb(reqId, model, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), _options.Esb.SamsoniteReverseUrl, _options.Esb.ApiKey);


                newTrx.IsSuccess = response.IsSuccess;
                newTrx.Message = response.Message;
                newTrx.RsCode = response.RsCode;

                revResult = response.IsSuccess;
            }

            _logger.LogInformation($"RId- {reqId} - IssueTrxRev ByTrxCode Tid:{trxId} - Rev: {revResult} trxCode: {originalTrx.TransactionCode}");

            return revResult;
        }


        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, IssueTransaction newTrx, IssueTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async cancellationToken => serializedResult = await response.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                    switch (serializedResult)
                    {
                        case ResponseModel model:
                            {
                                var tranMoneyReturn = model.TransferMoneyReturnVOList?.FirstOrDefault();
                                newTrx.ErrorCode = tranMoneyReturn?.RsCode;
                                newTrx.Message = tranMoneyReturn?.ErrorMessage;
                                newTrx.DocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                newTrx.SecondDocNumber = tranMoneyReturn?.OtherValues.GetValue("documentNumber");
                                newTrx.TransactionCode = tranMoneyReturn?.TransactionCode;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                newTrx.ErrorCode = generalModel.rsCode;
                                newTrx.Message = generalModel.errorMessage;
                                newTrx.TransactionCode = generalModel.transactionCode;
                                break;
                            }
                    }
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Issue, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - IssueCalcRevByBillSerial Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, IssueTransaction newTrx)
        {
            _logger.LogInformation($"RId- {reqId} - CalcReverseByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            newTrx.ErrorCode = response.ErrorCode;
            newTrx.Message = response.Message;
            newTrx.RsCode = response.RsCode;
            newTrx.TransactionCode = response.TransactionCode;
            newTrx.IsSuccess = response.IsSuccess;
            newTrx.DocNumber = response.DocNumber;
            newTrx.SecondDocNumber = response.SecondDocNumber;
            return response.IsSuccess;
        }
        #endregion

        #region PrivateMethods

        private IssueTransaction GetDbModel(IssueTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new IssueTransaction
            {
                BillSerialNumber = transaction.BillSerialNumber,
                DestinationTransferInfoList = transaction.DestinationTransferInfoList,
                ErrorCode = transaction.ErrorCode,
                PaymentId = transaction.PaymentId,
                SecondDocNumber = transaction.SecondDocNumber,
                SecondPaymentId = transaction.SecondPaymentId,
                SecondaryBillSerialNumber = transaction.SecondaryBillSerialNumber,
                SourceAccountNumber = transaction.SourceAccountNumber,
                TotalAmount = transaction.TotalAmount,
                TransactionType = TransactionKind.IssueDocumentReverse,
                TransactionId = transaction.TransactionId,
                FlowIndex = transaction.FlowIndex,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                Branch = transaction.Branch,
                MetaData = transaction.MetaData
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to IssueTrxRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var IssueTransactions = dc.IssueTransaction.Where(a => a.TransactionId == trxId).ToList();

                    if (!IssueTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (IssueTransactions.Any(a => a.TransactionType == TransactionKind.IssueDocumentReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V01 already rev Tid:{trxId}");
                        return (IssueTransactions.LastOrDefault(a => a.TransactionType == TransactionKind.IssueDocumentReverse && a.IsSuccess), true);
                    }

                    var transaction = IssueTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.IssueDocument);
                    if (transaction != null)
                    {
                        var newTrx = GetDbModel(transaction);

                        if (_options.Btm.IssueReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, transaction, token);
                        else
                        {
                            if (string.IsNullOrEmpty(transaction.BillSerialNumber))
                            {
                                _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V01 notExist BillNumber Tid:{trxId}");
                                return (null, false);
                            }
                            revResult.IsSuccess = await DoReverseByBillSerial(reqId, trxId, newTrx, transaction);
                        }

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.IssueTransaction.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - IssueTrxRev.V01 Tid:{trxId} - RTid:{reqTrxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.IssueDocument);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to IssueTrxRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.IssueTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(transaction);

                    bool IssuedInSamsonie = transaction.TransferType?.ToLowerInvariant() == "samsoniteissuedocument";
                    if (_options.Btm.IssueReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                    {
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
                        if (IssuedInSamsonie)
                            revResult.IsSuccess = await DoReverseInSamsonite(reqId, trxId, reqTrxId, newTrx, transaction, token);
                        else
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, transaction, token);
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(transaction.BillSerialNumber))
                        {
                            _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V02 BillSerialNumber notExist Tid:{trxId}");
                            return revResult;
                        }
                        revResult.IsSuccess = await DoReverseByBillSerial(reqId, trxId, newTrx, transaction);
                    }

                    newTrx.IsSuccess = revResult.IsSuccess;
                    newTrx.InsertDate = DateTime.Now;
                    revResult.Message = newTrx.Message;
                    revResult.ReverseResult = revResult.IsSuccess ? IssueReverseResult.Set(newTrx) : null;
                    await dc.IssueTransaction.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - IssueTrxRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - IssueTrxRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

    }

    public class UserClaimModel
    {
        public string AccessToken { get; set; }
    }
}
