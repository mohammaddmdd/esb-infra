using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.InstallmentPaymentTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class InstalmentOfflineReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.InstallmentOffline;

        public InstalmentOfflineReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, InstallmentPaymentTransaction dbInsertModel, InstallmentPaymentTransaction dbModel, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to InstallmentPaymentRev ByTid:{trxId}");
            bool revResult = false;

            if (string.IsNullOrEmpty(dbModel.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(dbModel.RequestZone, dbModel.DestinationZone), dbModel.InsertDate,
                    _options.Core.Url.GetEndPointAddress(dbModel.EndPointAddress, _options.UseDbHost));
                dbModel.TransactionCode = trxCodeResponse.TrxCode;
                dbInsertModel.RsCode = trxCodeResponse.RsCode;
                dbInsertModel.Message = trxCodeResponse.Message;
                dbInsertModel.ErrorCode = trxCodeResponse.ErrorCode;
                if (!trxCodeResponse.IsSuccess)
                    _logger.LogWarning($"RId- {reqId} - not Found TrxCode RTid:{reqTrxId}");

                revResult = trxCodeResponse.IsSuccess;
            }

            if (!string.IsNullOrEmpty(dbModel.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(dbModel.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var response = await _reverseHandler.SendReverseByTrxCodeFileNumber(reqId, reqTrxId, dbInsertModel.TransactionCode, dbInsertModel.FileNumber, "unreceive-installment-offline", QueueExecutorZoneManager.Deserialize(dbModel.RequestZone, dbModel.DestinationZone),
                    _options.Core.Url.GetEndPointAddress(dbModel.EndPointAddress, _options.UseDbHost), token);
                revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            }
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, InstallmentPaymentTransaction dbInsertModel, InstallmentPaymentTransaction dbModel)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;

                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) =>
                        await Policy<dynamic>
                            .Handle<InvalidOperationException>()
                            .FallbackAsync(async (cancellationToken) => serializedResult = await response.XmlDeserialize<GeneralVO>())
                            .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<CustomerDepositsInfoVO>()))
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<InstallmentOfflineReverseResponse>());

                    switch (serializedResult)
                    {
                        case InstallmentOfflineReverseResponse model:
                            {
                                var loanFileResult = model.SearchLoanFiles?.FirstOrDefault();
                                dbInsertModel.ErrorCode = loanFileResult?.RsCode;
                                dbInsertModel.Message = loanFileResult?.ErrorMessage;
                                dbInsertModel.TransactionCode = loanFileResult?.TransactionCode;
                                dbInsertModel.FileNumber = loanFileResult?.Number;
                                break;
                            }
                        case CustomerDepositsInfoVO customerDepositsInfoModel:
                            {
                                dbInsertModel.ErrorCode = customerDepositsInfoModel.rsCode;
                                dbInsertModel.Message = customerDepositsInfoModel.errorMessage;
                                break;
                            }
                        case GeneralVO generalModel:
                            {
                                dbInsertModel.ErrorCode = generalModel.rsCode;
                                dbInsertModel.Message = generalModel.errorMessage;
                                break;
                            }
                        default:
                            break;
                    }
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.InstallmentOffline, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentOfflineCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private InstallmentPaymentTransaction GetDbModel(InstallmentPaymentTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new InstallmentPaymentTransaction
            {
                TransactionType = TransactionKind.InstallmentOfflineReverse,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                ErrorCode = transaction.ErrorCode,
                TransactionCode = transaction.TransactionCode,
                Amount = transaction.Amount,
                SourceAccount = transaction.SourceAccount,
                EffectiveDate = transaction.EffectiveDate,
                FileNumber = transaction.FileNumber,
                Type = transaction.Type
            };
        }

        #endregion

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.InstallmentOfflineReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to InstallmentOfflineRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                await using var dc = new TransactionsContext();
                var installmentPaymentTransaction = dc.InstallmentPaymentTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                if (installmentPaymentTransaction == null)
                {
                    _logger.LogInformation($"RId- {reqId} - InstallmentOfflineRev.V02 notExist Tid:{trxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                if (!installmentPaymentTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != installmentPaymentTransaction.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - InstallmentOfflineRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{installmentPaymentTransaction.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(installmentPaymentTransaction);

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
                            _logger.LogInformation($"RId- {reqId} - RequestSendWithAccessTokenFromUserClaim:{token.Substring(0, 10)}...{token.Substring(token.Length - 10, token.Length)}");
                        }

                    }
                }
                revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, installmentPaymentTransaction, token);
                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ? InstalmentOfflineReverseResult.Set(newTrx) : null;
                await dc.InstallmentPaymentTransactions.AddAsync(newTrx);
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - InstallmentOfflineRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - InstallmentOfflineRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }


    }
}
