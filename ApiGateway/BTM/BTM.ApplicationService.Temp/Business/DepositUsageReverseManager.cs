using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.ResponseModels;
using BTM.Domain.DepositUsageTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class DepositUsageReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.DepositUsage;

        public DepositUsageReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, DepositUsageTransaction newTrx, DepositUsageTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to DepositUsageTransactionTrxRev ByTrxCode Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

            bool revResult = false;

            if (string.IsNullOrWhiteSpace(originalTrx.TransactionCode))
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

            if (!string.IsNullOrWhiteSpace(originalTrx.TransactionCode) && !_options.Job.ReverseJobInfo.NotValidTrxCode.Any(a => a.Equals(originalTrx.TransactionCode, StringComparison.OrdinalIgnoreCase)))
            {
                var response = await _reverseHandler.SendReverseByTrxCode(
                    reqId,
                    originalTrx.TransactionCode,
                    "remove-deposit-score-usage",
                    QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone),
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost),
                    "DepositUsage");

                revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            }

            _logger.LogInformation($"RId- {reqId} - DepositUsageTrxRev ByTrxCode Tid:{trxId} - Rev: {revResult} trxCode: {originalTrx.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, DepositUsageTransaction newTrx, DepositUsageTransaction originalTrx)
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
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ScoreUsageReverseResponseModel>());

                    switch (serializedResult)
                    {
                        case ScoreUsageReverseResponseModel model:
                            {
                                newTrx.ErrorCode = model?.RsCode;
                                newTrx.Message = model?.ErrorMessage;
                                newTrx.TransactionCode = model?.TransactionCode;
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.DepositUsage, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - DepositUsageCalcRevByTransactionCode Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        #endregion

        #region PrivateMethods

        private DepositUsageTransaction GetDbModel(DepositUsageTransaction transaction)
        {
            if (transaction == null)
                return null;

            return new DepositUsageTransaction
            {
                TransactionType = TransactionKind.DepositUsageReverse,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                InsertDate = transaction.InsertDate,
                ErrorCode = transaction.ErrorCode,
                Message = transaction.Message,
                FromDate = transaction.FromDate,
                ToDate = transaction.ToDate,
                DepositNumber = transaction.DepositNumber,
                FileNumber = transaction.FileNumber,
                UsedAmount = transaction.UsedAmount,
                BranchCode = transaction.BranchCode,
                Rate = transaction.Rate,
                RemainingAmount = transaction.RemainingAmount,
                UsedAverageAmount = transaction.UsedAverageAmount,
                Amount = transaction.Amount,
                ReturnTerm = transaction.ReturnTerm,
                StandardRate = transaction.StandardRate,
                ScoreStorageType = transaction.ScoreStorageType,
                RemainingWithRate = transaction.RemainingWithRate,
                TransactionCode = transaction.TransactionCode
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            return (null, false);
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.DepositUsage);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to DepositUsageRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                var transactionContext = new TransactionsContext();
                var DepositUsageTransaction = transactionContext.DepositUsageTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);
                if (DepositUsageTransaction == null)
                {
                    _logger.LogInformation($"RId- {reqId} - DepositUsageRev.V02 notExist Tid:{trxId} - RTid:{reqTrxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                if (!DepositUsageTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != DepositUsageTransaction.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - DepositUsageRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{DepositUsageTransaction.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(DepositUsageTransaction);

                revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, DepositUsageTransaction);

                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ? DepositUsageReverseResult.Set(newTrx) : null;
                await transactionContext.DepositUsageTransactions.AddAsync(newTrx);
                await transactionContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - DepositUsageRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - DepositUsageRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}