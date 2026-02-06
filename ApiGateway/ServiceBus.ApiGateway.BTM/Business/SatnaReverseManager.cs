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
    public class SatnaReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;

        public SatnaReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, SatnaTransaction dbInsertModel, SatnaTransaction dbModel)
        {
            _logger.LogInformation($"RId- {reqId} - Try to SatnaRev ByTid:{trxId}");
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, dbModel.RequestZone, "reverse-c2c-message", dbModel.Branch);
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, SatnaTransaction dbInsertModel, SatnaTransaction dbModel)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) => serializedResult = await response.XmlDeserialize<SatnaGeneralVo>())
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
                        case SatnaGeneralVo generalModel:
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.Satna, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private SatnaTransaction GetDbModel(SatnaTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new SatnaTransaction
            {
                TransactionCode = transaction.TransactionCode,
                TransactionType = TransactionKind.SatnaReverse,
                SourceDepositNumber = transaction.SourceDepositNumber,
                AccountType = transaction.AccountType,
                Amount = transaction.Amount,
                CustomerNumber = transaction.CustomerNumber,
                Date = transaction.Date,
                DepositIBAN = transaction.DepositIBAN,
                DestAccount = transaction.DestAccount,
                DestinationIBAN = transaction.DestinationIBAN,
                FullName = transaction.FullName,
                NationalCode = transaction.NationalCode,
                SpecialNumber = transaction.SpecialNumber,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                UserReferenceNumber = transaction.UserReferenceNumber,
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
                _logger.LogInformation($"RId- {reqId} - Try to SatnaRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var contextObject = dc.SatnaTransactions.Where(a => a.TransactionId == trxId);

                    if (!contextObject.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (contextObject.Any(a => a.TransactionType == TransactionKind.SatnaReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 already rev Tid:{trxId}");
                        return (contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.SatnaReverse && a.IsSuccess), true);
                    }

                    var transaction = contextObject.FirstOrDefault(a => a.TransactionType == TransactionKind.Satna);
                    if (transaction != null)
                    {
                        var satnaTran = GetDbModel(transaction);

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, satnaTran, transaction);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = satnaTran;

                        satnaTran.InsertDate = DateTime.Now;
                        satnaTran.IsSuccess = revResult.IsSuccess;
                        await dc.SatnaTransactions.AddAsync(satnaTran);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId)
        {
            var revResult = new DoReverseResult(TransactionKind.Satna);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to SatnaRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.SatnaTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - SatnaRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var satnaTran = GetDbModel(transaction);

                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, satnaTran, transaction);
                    revResult.Message = satnaTran.Message;
                    satnaTran.InsertDate = DateTime.Now;
                    satnaTran.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? SatnaReverseResult.Set(satnaTran) : null;
                    await dc.SatnaTransactions.AddAsync(satnaTran);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - SatnaRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - SatnaRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
