using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.AssuranceTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class AssuranceEditReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.AssuranceEdit;

        public AssuranceEditReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region Reverse Methods

        private async Task<bool> DoReverseBySerial(string reqId, string trxId, AssuranceEditTransaction newTrx, AssuranceEditTransaction originalTrx)
        {
            var metaData = originalTrx?.MetaData?
            .ToSafeString()
            .DecryptText(_options.Esb.SymmetricKey)?
            .JsonDeserialize<MetaData>();

            var response = await _reverseHandler.SendReverseBySerial(reqId, originalTrx.Serial, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), 
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), "cancel-edit-insurance", metaData);
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> DoReverseByTrxCode(string reqId, string trxId, string reqTrxId, AssuranceEditTransaction newTrx, AssuranceEditTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to AssuranceEditRev ByTrxCode Tid:{trxId} - trxCode:{originalTrx.TransactionCode}");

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
                var metaData = originalTrx?.MetaData?
                .ToSafeString()
                .DecryptText(_options.Esb.SymmetricKey)?
                .JsonDeserialize<MetaData>();

                var response = await _reverseHandler.SendReverseByTrxCode(reqId, originalTrx.TransactionCode, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), originalTrx.InsertDate,
                    _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), null, metaData);
                revResult = CalcReverseResponse(reqId, trxId, response, newTrx);
            }

            _logger.LogInformation($"RId- {reqId} - AssuranceEditRev ByTrxCode Tid:{trxId} - Rev:{revResult} trxCode:{originalTrx.TransactionCode}");

            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, AssuranceEditTransaction newTrx, AssuranceEditTransaction originalTrx)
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.AssuranceEdit, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                newTrx.Message = ex.Message;
                newTrx.RsCode = 0;
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - AssuranceEditCalcRevBySerial Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private bool CalcReverseResponse(string reqId, string trxId, ReverseByTrxCodeResponseModel response, AssuranceEditTransaction dbInsertModel)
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

        private AssuranceEditTransaction GetDbModel(AssuranceEditTransaction transaction)
        {
            if (transaction == null)
                return null;

            return new AssuranceEditTransaction
            {
                TransactionType = TransactionKind.AssuranceEditReverse,
                Serial = transaction.Serial,
                BankAccount = transaction.BankAccount,
                BankComment = transaction.BankComment,
                BankShare = transaction.BankShare,
                CustomerAccount = transaction.CustomerAccount,
                CustomerComment = transaction.CustomerComment,
                DifferenceInsuranceAmount = transaction.DifferenceInsuranceAmount,
                InsuranceCompany = transaction.InsuranceCompany,
                InsuranceDate = transaction.InsuranceDate,
                InsuranceDeadLine = transaction.InsuranceDeadLine,
                InsuranceNumber = transaction.InsuranceNumber,
                InsurerAccount = transaction.InsurerAccount,
                InsurerComment = transaction.InsurerComment,
                InsurerShare = transaction.InsurerShare,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                MetaData = transaction.MetaData
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to AssuranceEditRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.AssuranceEditTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.AssuranceEditReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.AssuranceEditReverse && a.IsSuccess), true);
                    }

                    var originalTrx = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.AssuranceEdit && !string.IsNullOrWhiteSpace(a.Serial));

                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        if (_options.Btm.AssuranceReverseByTrxCode && originalTrx.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                            revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, originalTrx);
                        else
                            revResult.IsSuccess = await DoReverseBySerial(reqId, trxId, newTrx, originalTrx);

                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.AssuranceEditTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - AssuranceEditRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }
            _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");
            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.AssuranceEdit);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to AssuranceEditRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {

                    var originalTrx = dc.AssuranceEditTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (originalTrx == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{originalTrx.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(originalTrx);

                    if (_options.Btm.AssuranceReverseByTrxCode && originalTrx.CreateDateTime > _options.Btm.ReverseByOldVersionDateTime.GetValueOrDefault())
                        revResult.IsSuccess = await DoReverseByTrxCode(reqId, trxId, reqTrxId, newTrx, originalTrx);
                    else
                    {
                        if (string.IsNullOrWhiteSpace(originalTrx.Serial))
                        {
                            _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V02 Serial notExist Tid:{trxId}");
                            return revResult;
                        }
                        revResult.IsSuccess = await DoReverseBySerial(reqId, trxId, newTrx, originalTrx);
                    }

                    revResult.Message = newTrx.Message;
                    newTrx.InsertDate = DateTime.Now;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? AssuranceEditReverseResult.Set(newTrx) : null;
                    await dc.AssuranceEditTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - AssuranceEditRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }
            _logger.LogInformation($"RId- {reqId} - AssuranceEditRev.V02  RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
