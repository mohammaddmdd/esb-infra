using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class CurrencyExchangeRequestAndGetResponseReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.CurrencyExchangeRequestAndGetResponse;

        public CurrencyExchangeRequestAndGetResponseReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, CurrencyExchangeTransaction newTrx, CurrencyExchangeTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to CurrencyExchangeRequestAndGetResponseTrxRev ByTrxCode Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

            bool revResult = false;
            MetaData metaData = null;
            if (!string.IsNullOrEmpty(token))
            {
                metaData = new MetaData
                {
                    AccessToken = token,
                };
            }
            else if (!string.IsNullOrEmpty(originalTrx.MetaData))
            {
                metaData = originalTrx.MetaData.DecryptText(_options.Esb.SymmetricKey)?.JsonDeserialize<MetaData>();
            }

            if (string.IsNullOrEmpty(originalTrx.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), metaData);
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
                var response = await _reverseHandler.SendReverseByTrxCode(reqId, originalTrx.TransactionCode, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), originalTrx.BranchCode,metaData);
                revResult = CalcReverseResponse(reqId, trxId, response, newTrx);
            }

            _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev ByTrxCode Tid:{trxId} - Rev: {revResult} trxCode: {originalTrx.TransactionCode}");

            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, CurrencyExchangeTransaction newTrx)
        {
            _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseReverseByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            newTrx.ErrorCode = response.ErrorCode;
            newTrx.Message = response.Message;
            newTrx.RsCode = response.RsCode;
            newTrx.TransactionCode = response.TransactionCode;
            newTrx.IsSuccess = response.IsSuccess;
            return response.IsSuccess;
        }
        #endregion

        #region PrivateMethods

        private CurrencyExchangeTransaction GetDbModel(CurrencyExchangeTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new CurrencyExchangeTransaction
            {
                ErrorCode = transaction.ErrorCode,
                TransactionType = TransactionKind.CurrencyExchangeRequestAndGetResponseReverse,
                TransactionId = transaction.TransactionId,
                FlowIndex = transaction.FlowIndex,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                ExchangeType = transaction.ExchangeType,
                ReceivedExchangeRate = transaction.ReceivedExchangeRate,
                PaymentExchangeRate = transaction.PaymentExchangeRate,
                ReceivedCurrencyAmount = transaction.ReceivedCurrencyAmount,
                PaymentCurrencyAmount = transaction.PaymentCurrencyAmount,
                SourceReceivedType = transaction.SourceReceivedType,
                SourcePaymentType = transaction.SourcePaymentType,
                SourceReceivedNumber = transaction.SourceReceivedNumber,
                SourcePaymentNumber = transaction.SourcePaymentNumber,
                BranchCode = transaction.BranchCode,
                TransactionCode = transaction.TransactionCode
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CurrencyExchangeRequestAndGetResponseTrxRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var currencyExchangeRequestAndGetResponseTransactions = dc.CurrencyExchangeTransactions.Where(a => a.TransactionId == trxId).ToList();

                    if (!currencyExchangeRequestAndGetResponseTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (currencyExchangeRequestAndGetResponseTransactions.Any(a => a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponseReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V01 already rev Tid:{trxId}");
                        return (currencyExchangeRequestAndGetResponseTransactions.LastOrDefault(a => a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponseReverse && a.IsSuccess), true);
                    }

                    var transaction = currencyExchangeRequestAndGetResponseTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponse);
                    if (transaction != null)
                    {
                        var newTrx = GetDbModel(transaction);

                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, transaction, token);

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.CurrencyExchangeTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V01 Tid:{trxId} - RTid:{reqTrxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.CurrencyExchangeRequestAndGetResponse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CurrencyExchangeRequestAndGetResponseTrxRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.CurrencyExchangeTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(transaction);

                    revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, transaction, token);

                    newTrx.IsSuccess = revResult.IsSuccess;
                    newTrx.InsertDate = DateTime.Now;
                    revResult.Message = newTrx.Message;
                    revResult.ReverseResult = revResult.IsSuccess ? CurrencyExchangeRequestAndGetResponseReverseResult.Set(newTrx) : null;
                    await dc.CurrencyExchangeTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CurrencyExchangeRequestAndGetResponseTrxRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}