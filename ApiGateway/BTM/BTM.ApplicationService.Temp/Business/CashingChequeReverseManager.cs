using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.CashingChequeTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class CashingChequeReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.CashingCheque;

        public CashingChequeReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseBySayadId(string reqId, string SayadId, string reqTrxId, CashingChequeTransaction newTrx, CashingChequeTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to CashingChequeRev BySayadId:{SayadId}");

            var metaData = originalTrx.MetaData?
                    .ToSafeString()
                    .DecryptText(_options.Esb.SymmetricKey)?
                    .JsonDeserialize<MetaData>();

            if (!string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                metaData.AccessToken = token;
            }
            var response = await _reverseHandler.SendRequestCoreBySayadId(reqId, SayadId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), "reverse-CashingCheque-message",
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost),"", metaData);
            var revResult = await CalcReverseResponse(reqId, reqTrxId, SayadId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string sayadId, string response, CashingChequeTransaction newTrx, CashingChequeTransaction originalTrx)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    var responseModel = await response.XmlDeserialize<GeneralVO>();
                    newTrx.ErrorCode = responseModel.rsCode;
                    newTrx.Message = responseModel.errorMessage;
                }
                else
                {
                    newTrx.RsCode = 804;
                    newTrx.Message = "No Response from Service";
                    newTrx.ErrorCode = "TimeOut";
                }

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.CashingCheque, newTrx.ErrorCode, originalTrx.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                newTrx.RsCode = serviceCallValidate.RsCode;
                newTrx.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} - SayadId:{sayadId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CashingChequeCalcRev Tid:{trxId}  - SayadId:{sayadId}- res:{revResult}");

            return revResult;
        }

        private CashingChequeTransaction GetDbModel(CashingChequeTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new CashingChequeTransaction
            {
                TransactionType = TransactionKind.CashingChequeReverse,
                Amount = transaction.Amount,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                ErrorCode = transaction.ErrorCode,
                SayadId = transaction.SayadId,
                DepositNumber = transaction.DepositNumber,
                HolderIban = transaction.DepositNumber,
                DueDate = transaction.DueDate,
                MetaData = transaction.MetaData
            };
        }

        #endregion

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.CashingChequeReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to CashingChequeRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                await using var dc = new TransactionsContext();
                var CashingChequeTransactions = dc.CashingChequeTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                if (CashingChequeTransactions == null)
                {
                    _logger.LogInformation($"RId- {reqId} - CashingChequeRev.V02 notExist Tid:{trxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                if (!CashingChequeTransactions.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != CashingChequeTransactions.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - CashingChequeRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{CashingChequeTransactions.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(CashingChequeTransactions);

                revResult.IsSuccess = await DoReverseBySayadId(reqId, CashingChequeTransactions.SayadId, reqTrxId, newTrx, CashingChequeTransactions, token);
                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ?
                                        new CashingChequeReverseResult
                                        {
                                            IsSuccess = revResult.IsSuccess,
                                            Message = newTrx.Message,
                                            RsCode = newTrx.RsCode,
                                            TransactionDate = DateTime.Now,
                                            TransactionKind = TransactionKind.CashingChequeReverse
                                        }
                                        : null;
                await dc.CashingChequeTransactions.AddAsync(newTrx);
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - CashingChequeRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - CashingChequeRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }


    }
}
