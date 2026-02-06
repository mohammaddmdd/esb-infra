using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.DepositStateChangesTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using GeneralVO = ServiceBus.ApiGateway.Core.Business.Mediator.GeneralVO;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{
    public class BlockAmountForSiaghReverseManager :IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.BlockAmountForSiagh;


        public BlockAmountForSiaghReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, DepositStateChangesTransaction newTrx, DepositStateChangesTransaction originalTrx)
        {
            _logger.LogInformation($"RId- {reqId} - Try to BlockAmountForSiaghRev ByTid:{trxId}");
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), "reverse-block-deposit",
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost));
            var revResult = await CalcReverseResponse(reqId, trxId, response, newTrx, originalTrx);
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.BlockAmountForSiagh, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev Tid:{trxId} - res:{revResult}");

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
                FlowIndex = transaction.FlowIndex,
                LetterNumber = transaction.LetterNumber,
                Organization = transaction.Organization,
                PersonCode = transaction.PersonCode,
                PersonType = transaction.PersonType,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                Transaction = transaction.Transaction,
                TransactionCode = transaction.TransactionCode,
                TransactionId = transaction.TransactionId,
                TransactionType = TransactionKind.BlockAmountForSiaghReverse,
                TrackingCode = transaction.TrackingCode
            };
            return copy;
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BlockAmountForSiaghRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var depositStateChangesTransactions = dc.DepositStateChangesTransaction.Where(a => a.TransactionId == trxId && a.TransactionType == TransactionKind);

                    if (!depositStateChangesTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (depositStateChangesTransactions.Any(a => a.TransactionType == TransactionKind.BlockAmountForSiaghReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} -BlockAmountForSiaghRev.V01 already rev Tid:{trxId}");
                        return (depositStateChangesTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.BlockAmountForSiaghReverse && a.IsSuccess), true);
                    }

                    var originalTrx = depositStateChangesTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.BlockAmountForSiagh);
                    if (originalTrx != null)
                    {
                        var newtTrx = GetDbModel(originalTrx);

                        revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newtTrx, originalTrx);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newtTrx;

                        newtTrx.InsertDate = DateTime.Now;
                        newtTrx.IsSuccess = revResult.IsSuccess;
                        await dc.DepositStateChangesTransaction.AddAsync(newtTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - BlockAmountForSiaghRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.BlockAmountForSiagh);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to BlockAmountForSiaghRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var originalTrx = dc.DepositStateChangesTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId && w.TransactionType == TransactionKind);

                    if (originalTrx == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{originalTrx.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(originalTrx);

                    revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx);
                    revResult.Message = newTrx.Message;
                    newTrx.InsertDate = DateTime.Now;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? BlockDepositReverseResult.Set(newTrx) : null;
                    await dc.DepositStateChangesTransaction.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - BlockAmountForSiaghRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - BlockAmountForSiaghRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
