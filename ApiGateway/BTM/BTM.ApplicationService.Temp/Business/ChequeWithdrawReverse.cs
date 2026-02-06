using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.ChequeWithrawTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ChequeWithdrawReverse : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.ChequeWithraw;

        public ChequeWithdrawReverse(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, ChequeWithrawTransaction newTrx, ChequeWithrawTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to ChequeWithdrawTrx ByTrxCode Tid:{trxId} - trxCode: {originalTrx.TransactionCode}");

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
                var response = await _reverseHandler.SendReverseCancelSettleByTrxCode(reqId, originalTrx.TransactionCode, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone),
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
                revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            }

            _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{originalTrx.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, ChequeWithrawTransaction newTrx, ChequeWithrawTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = await response.XmlDeserialize<GeneralVO>();
                    newTrx.ErrorCode = model?.rsCode;
                    newTrx.Message = model?.errorMessage;
                    newTrx.TransactionCode = model?.transactionCode;
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }
                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.ChequeWithdraw, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                newTrx.ErrorCode = "1";
                newTrx.Message = "عدم وجود اطلاعات";
                newTrx.RsCode = 0;
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ChequeWithdrawCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        #endregion

        #region PrivateMethods

        private ChequeWithrawTransaction GetDbModel(ChequeWithrawTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new ChequeWithrawTransaction
            {
                TransactionType = TransactionKind.ChequeWithrawReverse,
                SayadNumber = transaction.SayadNumber,
                Seri = transaction.Seri,
                Serial = transaction.Serial,
                TypeOfCreditorCustomer = transaction.TypeOfCreditorCustomer,
                CurrencySwiftCode = transaction.CurrencySwiftCode,
                Date = transaction.Date,
                CreditorNationalCode = transaction.CreditorNationalCode,
                DocumentComment = transaction.DocumentComment,
                Amount = transaction.Amount,
                CarrierAddress = transaction.CarrierAddress,
                CarrierLastName = transaction.CarrierLastName,
                CarrierMobileNumber = transaction.CarrierMobileNumber,
                CarrierName = transaction.CarrierName,
                CarrierNationalCode = transaction.CarrierNationalCode,
                CarrierNationalityIsoCode = transaction.CarrierNationalityIsoCode,
                CarrierPostalCode = transaction.CarrierPostalCode,
                CommittedDepositNumber = transaction.CommittedDepositNumber,
                CreditorDepositNumber = transaction.CreditorDepositNumber,
                CreditorMobileNumber = transaction.CreditorMobileNumber,
                CreditorPostalCode = transaction.CreditorPostalCode,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime
            };
        }

        #endregion


        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChequeWithdrawTrx.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var chequeWithrawTransactions = dc.ChequeWithrawTransactions.Where(a => a.TransactionId == trxId);

                    if (!chequeWithrawTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (chequeWithrawTransactions.Any(a => a.TransactionType == TransactionKind.ChequeWithrawReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V01 already rev Tid:{trxId}");
                        return (chequeWithrawTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.ChequeWithrawReverse && a.IsSuccess), true);
                    }

                    var originalTrx = chequeWithrawTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.ChequeWithraw && !string.IsNullOrWhiteSpace(a.TransactionCode));

                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, originalTrx);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.ChequeWithrawTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ChequeWithdrawTrx.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.ChequeWithraw);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChequeWithdrawTrx.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var chequeWithrawTransaction = dc.ChequeWithrawTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (chequeWithrawTransaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!chequeWithrawTransaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != chequeWithrawTransaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V02 OriginalTrxUnSuccess SkipRev RsCode:{chequeWithrawTransaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(chequeWithrawTransaction);

                    revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, chequeWithrawTransaction);

                    newTrx.InsertDate = DateTime.Now;
                    revResult.Message = newTrx.Message;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? ChequeWithrawReverseResult.Set(newTrx) : null;
                    await dc.ChequeWithrawTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - ChequeWithdrawTrx.V02 Tid:{trxId} - RTid:{reqTrxId} - {ex.Message}");
            }

            _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
