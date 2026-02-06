using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class ChequeWithdrawReverse : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public ChequeWithdrawReverse(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, ChequeWithrawTransaction dbInsertModel, ChequeWithrawTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to ChequeWithdrawTrx ByTrxCode Tid:{trxId} - trxCode:{dbModel.TransactionCode}");

            bool revResult = false;

            if (string.IsNullOrEmpty(dbModel.TransactionCode))
            {
                var trxCodeResponse = await _reverseHandler.FillTransactionCode(reqId, reqTrxId, dbModel.RequestZone, dbModel.InsertDate);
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
                var response = await _reverseHandler.SendReverseCancelSettleByTrxCode(reqId, dbModel.TransactionCode, dbModel.RequestZone);
                revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            }

            _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{dbModel.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, ChequeWithrawTransaction dbInsertModel, ChequeWithrawTransaction dbModel)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = await response.XmlDeserialize<GeneralVO>();
                    dbInsertModel.ErrorCode = model?.rsCode;
                    dbInsertModel.Message = model?.errorMessage;
                    dbInsertModel.TransactionCode = model?.transactionCode;
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }
                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.ChequeWithdraw, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                dbInsertModel.ErrorCode = "1";
                dbInsertModel.Message = "عدم وجود اطلاعات";
                dbInsertModel.RsCode = 0;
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
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime
            };
        }

        #endregion


        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChequeWithdrawTrx.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.ChequeWithrawTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.ChequeWithrawReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.ChequeWithrawReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.ChequeWithraw && !string.IsNullOrWhiteSpace(a.TransactionCode));

                    if (transaction != null)
                    {
                        var chequeWithdrawTran = GetDbModel(transaction);

                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, chequeWithdrawTran, transaction);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = chequeWithdrawTran;

                        chequeWithdrawTran.InsertDate = DateTime.Now;
                        chequeWithdrawTran.IsSuccess = revResult.IsSuccess;
                        await dc.ChequeWithrawTransactions.AddAsync(chequeWithdrawTran);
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

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.ChequeWithraw);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to ChequeWithdrawTrx.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.ChequeWithrawTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108; 
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - ChequeWithdrawTrx.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var chequeWithdrawTran = GetDbModel(transaction);

                    revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, chequeWithdrawTran, transaction);

                    chequeWithdrawTran.InsertDate = DateTime.Now;
                    revResult.Message = chequeWithdrawTran.Message;
                    chequeWithdrawTran.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? ChequeWithrawReverseResult.Set(chequeWithdrawTran) : null;
                    await dc.ChequeWithrawTransactions.AddAsync(chequeWithdrawTran);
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
