using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using GeneralVO = ServiceBus.ApiGateway.Core.Business.Mediator.GeneralVO;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class UnBlockDepositReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public UnBlockDepositReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, DepositStateChangesTransaction dbInsertModel, DepositStateChangesTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to UnBlockDepositRev ByTid:{trxId}");
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, dbModel.RequestZone, "reverse-unblock-deposit");
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, DepositStateChangesTransaction dbInsertModel, DepositStateChangesTransaction dbModel)
        {
            bool revResult = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<GeneralVO>();
                    dbInsertModel.ErrorCode = responseModel.rsCode;
                    dbInsertModel.Message = responseModel.errorMessage;
                }
                else
                {
                    dbInsertModel.RsCode = 804;
                    dbInsertModel.Message = "No Response from Service";
                    dbInsertModel.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.UnBlockDeposit, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }
            _logger.LogInformation($"RId- {reqId} - UnBlockDepositRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private DepositStateChangesTransaction GetDbModel(DepositStateChangesTransaction transaction)
        {
            var copy = new DepositStateChangesTransaction()
            {
                AccountNumber = transaction.AccountNumber,
                BaseDateTime = transaction.BaseDateTime,
                BlockAmount = transaction.BlockAmount,
                BlockLetterNumber = transaction.BlockLetterNumber,
                BlockedAmount = transaction.BlockedAmount,
                CreateDateTime = transaction.CreateDateTime,
                DueDate = transaction.DueDate,
                ErrorCode = transaction.ErrorCode,
                FlowIndex = transaction.FlowIndex,
                LetterNumber = transaction.LetterNumber,
                Organization = transaction.Organization,
                PersonCode = transaction.PersonCode,
                PersonType = transaction.PersonType,
                RequestZone = transaction.RequestZone,
                Transaction = transaction.Transaction,
                TransactionCode = transaction.TransactionCode,
                TransactionId = transaction.TransactionId,
                TransactionType = TransactionKind.UnblockDepositReverse
            };
            return copy;
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to UnblockDeposit.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.DepositStateChangesTransaction.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - UnblockDeposit.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.UnblockDepositReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - UnblockDeposit.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.UnblockDepositReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.UnblockDeposit);
                    if (transaction != null)
                    {
                        var reverseTransaction = GetDbModel(transaction);

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, reverseTransaction, transaction);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = reverseTransaction;

                        reverseTransaction.InsertDate = DateTime.Now;
                        reverseTransaction.IsSuccess = revResult.IsSuccess;
                        await dc.DepositStateChangesTransaction.AddAsync(reverseTransaction);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - UnblockDeposit.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - UnblockDeposit.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - UnblockDeposit.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.UnblockDeposit);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to UnblockDeposit.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.DepositStateChangesTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - UnblockDeposit.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - UnBlockDepositRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var reverseTransaction = GetDbModel(transaction);

                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, reverseTransaction, transaction);
                    revResult.Message = reverseTransaction.Message;
                    reverseTransaction.InsertDate = DateTime.Now;
                    reverseTransaction.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? UnBlockDepositReverseResult.Set(reverseTransaction) : null;
                    await dc.DepositStateChangesTransaction.AddAsync(reverseTransaction);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - UnblockDeposit.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - UnblockDeposit.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
