using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class PayaReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public PayaReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId,string trxId ,string reqTrxId, PayaTransaction dbInsertModel, PayaTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to PayaRev ByTid:{trxId}");
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, dbModel.RequestZone, "reverse-ct-request", dbModel.Branch);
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
                CreateDateTime = transaction.CreateDateTime,
                IsAutoVerify = transaction.IsAutoVerify,
                BaseDateTime = transaction.BaseDateTime,
                IsDirectVerify = transaction.IsDirectVerify,
                Branch = transaction.Branch
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PayaRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.PayaTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.PayaReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.PayaReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.Paya);

                    if (transaction != null)
                    {
                        var payaTran = GetDbModel(transaction);

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, payaTran, transaction);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = payaTran;

                        payaTran.InsertDate = DateTime.Now;
                        payaTran.IsSuccess = revResult.IsSuccess;
                        await dc.PayaTransactions.AddAsync(payaTran);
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

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.Paya);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PayaRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.PayaTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var payaTran = GetDbModel(transaction);

                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, payaTran, transaction);

                    revResult.Message = payaTran.Message;
                    payaTran.InsertDate = DateTime.Now;
                    payaTran.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess?PayaReverseResult.Set(payaTran):null;
                    await dc.PayaTransactions.AddAsync(payaTran);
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
    }
}
