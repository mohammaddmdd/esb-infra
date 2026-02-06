using BTM.Domain.DepositStateChangesTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
namespace BTM.ApplicationService.Temp.Business
{
    public class PodBlockAccountReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.PodBlockAccount;

        public PodBlockAccountReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PodBlockAccountRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var depositStateChangesTransactions = dc.DepositStateChangesTransaction.Where(a => a.TransactionId == trxId);

                    if (!depositStateChangesTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (depositStateChangesTransactions.Any(a => a.TransactionType == TransactionKind.PodBlockAccountReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V01 already rev Tid:{trxId}");
                        return (depositStateChangesTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PodBlockAccountReverse && a.IsSuccess), true);
                    }

                    var transaction = depositStateChangesTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PodBlockAccount);
                    if (transaction != null)
                    {
                        var reqObj = new
                        {
                            LetterNumber = transaction.BlockLetterNumber,
                            Iban = transaction.AccountNumber,
                            BlockId = transaction.BlockOrUnBlockLetterId,
                            LetterOrganization = transaction.Organization,
                            Port = transaction.Port,
                            TransactionId = reqTrxId,
                            TrackingCode = transaction.TrackingCode
                        }.ToJson();

                        var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodBlockAccountReverseUrl, _options.Esb.ApiKey);
                        var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodBlockAccount, result.RsCode.ToString(), transaction.InsertDate);
                        revResult.IsSuccess = serviceCallValidate.IsSuccess;


                        if (revResult.IsSuccess)
                            revResult.ReverseObj = new DepositStateChangesTransaction
                            {
                                TransactionType = TransactionKind.PodBlockAccountReverse,
                                InsertDate = DateTime.Now,
                                RequestZone = transaction.RequestZone,
                                DestinationZone = transaction.DestinationZone,
                                CreateDateTime = transaction.CreateDateTime,
                                RsCode = revResult.IsSuccess ? 1 : 0,
                                IsSuccess = revResult.IsSuccess,
                                AccountNumber = transaction.AccountNumber,
                                BlockAmount = transaction.BlockAmount,
                                BlockedAmount = transaction.BlockedAmount,
                                BlockLetterNumber = transaction.BlockLetterNumber,
                                BlockOrUnBlockLetterId = transaction.BlockOrUnBlockLetterId,
                                BlockTypes = transaction.BlockTypes,
                                DueDate = transaction.DueDate,
                                ErrorCode = transaction.ErrorCode,
                                FlowIndex = transaction.FlowIndex,
                                Id = transaction.Id,
                                LetterCause = transaction.LetterCause,
                                LetterNumber = transaction.LetterNumber,
                                Message = transaction.Message,
                                Organization = transaction.Organization,
                                PersonCode = transaction.PersonCode,
                                PersonType = transaction.PersonType,
                                Port = transaction.Port,
                                RequestId = transaction.RequestId,
                                TransactionCode = transaction.TransactionCode,
                                TransactionId = transaction.TransactionId,
                                TrackingCode = transaction.TrackingCode
                            };
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PodBlockAccountRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.PodBlockAccount);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PodBlockAccountRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var transaction = dc.DepositStateChangesTransaction.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                    if (transaction == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }
                    if (!transaction.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != transaction.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{transaction.RsCode} - Tid:{trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }
                    var reqObj = new
                    {
                        LetterNumber = transaction.BlockLetterNumber,
                        Iban = transaction.AccountNumber,
                        BlockId = transaction.BlockOrUnBlockLetterId,
                        LetterOrganization = transaction.Organization,
                        Port = transaction.Port,
                        TransactionId = reqTrxId,
                        TrackingCode = transaction.TrackingCode
                    }.ToJson();

                    var result = await _reverseHandler.SendReverseToEsb(reqId, reqObj, QueueExecutorZoneManager.Deserialize(transaction.Transaction.EsbRequestZone), _options.Esb.PodBlockAccountReverseUrl, _options.Esb.ApiKey);

                    var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PodBlockAccount, result.RsCode.ToString(), transaction.InsertDate);
                    revResult.IsSuccess = serviceCallValidate.IsSuccess;
                    revResult.Message = result.Message;
                    revResult.ReverseResult = revResult.IsSuccess ?
                        new PodBlockAccountReverseResult
                        {
                            TransactionDate = DateTime.Now,
                            TransactionKind = TransactionKind.PodBlockAccountReverse,
                        }
                        : null;
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PodBlockAccountRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PodBlockAccountRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
