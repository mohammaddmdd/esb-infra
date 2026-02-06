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
    public class AssuranceReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public AssuranceReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseBySerial(string reqId, string trxId, AssuranceTransaction dbInsertModel, AssuranceTransaction dbModel)
        {
            var response = await _reverseHandler.SendReverseBySerial(reqId, dbModel.Serial, dbModel.RequestZone, "remove-insurance");
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, AssuranceTransaction dbInsertModel, AssuranceTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to AssuranceRev ByTrxCode Tid:{trxId} - trxCode:{dbModel.TransactionCode}");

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
                var response = await _reverseHandler.SendReverseByTrxCode(reqId, dbModel.TransactionCode, dbModel.RequestZone, dbModel.InsertDate);
                revResult = CalcReverseResponse(reqId, trxId, response, dbInsertModel);
            }

            _logger.LogInformation($"RId- {reqId} - AssuranceRev ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{dbModel.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, AssuranceTransaction dbInsertModel, AssuranceTransaction dbModel)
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Assurance, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                dbInsertModel.Message = ex.Message;
                dbInsertModel.RsCode = 0;
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - AssuranceCalcRevBySerial Tid:{trxId} - res:{revResult}");
            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, AssuranceTransaction dbInsertModel)
        {
            _logger.LogInformation($"RId- {reqId} - CalcReverseByTrxCode Tid:{trxId} - res:{response.IsSuccess}");
            dbInsertModel.ErrorCode = response.ErrorCode;
            dbInsertModel.Message = response.Message;
            dbInsertModel.RsCode = response.RsCode;
            dbInsertModel.TransactionCode = response.TransactionCode;
            dbInsertModel.IsSuccess = response.IsSuccess;
            return response.IsSuccess;
        }
        #endregion

        #region PrivateMethods

        private AssuranceTransaction GetDbModel(AssuranceTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new AssuranceTransaction
            {
                InsuranceAmount = transaction.InsuranceAmount,
                InsuranceDate = transaction.InsuranceDate,
                InsuranceDeadLine = transaction.InsuranceDeadLine,
                InsuranceNumber = transaction.InsuranceNumber,
                RequestedInsurance = transaction.RequestedInsurance,
                InsuranceCompany = transaction.InsuranceCompany,
                Serial = transaction.Serial,
                CustomerAccount = transaction.CustomerAccount,
                CustomerComment = transaction.CustomerComment,
                InsurerShare = transaction.InsurerShare,
                InsurerComment = transaction.InsurerComment,
                BankShare = transaction.BankShare,
                BankComment = transaction.BankComment,
                InsurerAccount = transaction.InsurerAccount,
                BankAccount = transaction.BankAccount,
                TransactionId = transaction.TransactionId,
                TransactionType = TransactionKind.AssuranceReverse,
                FlowIndex = transaction.FlowIndex,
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
                _logger.LogInformation($"RId- {reqId} - Try to AssuranceRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.AssuranceTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.AssuranceReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.AssuranceReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.Assurance && !string.IsNullOrEmpty(a.Serial));
                    if (transaction != null)
                    {
                        var assuranceTran = GetDbModel(transaction);

                        if (_options.Btm.AssuranceReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, assuranceTran, transaction);
                        else
                            revResult.IsSuccess = await DoReverseBySerial(reqId, trxId, assuranceTran, transaction);

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = assuranceTran;

                        assuranceTran.InsertDate = DateTime.Now;
                        assuranceTran.IsSuccess = revResult.IsSuccess;
                        await dc.AssuranceTransactions.AddAsync(assuranceTran);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - AssuranceRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - AssuranceRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - AssuranceRev.V01 RTid:{reqTrxId} - Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.Assurance);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to AssuranceRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.AssuranceTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var assuranceTran = GetDbModel(transaction);

                    if (_options.Btm.AssuranceReverseByTrxCode && transaction.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, assuranceTran, transaction);
                    else
                    {
                        if (string.IsNullOrWhiteSpace(transaction.Serial))
                        {
                            _logger.LogInformation($"RId- {reqId} - AssuranceRev.V02 Serial notExist Tid:{trxId}");
                            return revResult;
                        }
                        revResult.IsSuccess = await DoReverseBySerial(reqId, trxId, assuranceTran, transaction);
                    }

                    revResult.Message = assuranceTran.Message;
                    assuranceTran.InsertDate = DateTime.Now;
                    assuranceTran.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? AssuranceReverseResult.Set(assuranceTran):null;
                    await dc.AssuranceTransactions.AddAsync(assuranceTran);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - AssuranceRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - AssuranceRev.V02 RTid:{reqTrxId}  Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
