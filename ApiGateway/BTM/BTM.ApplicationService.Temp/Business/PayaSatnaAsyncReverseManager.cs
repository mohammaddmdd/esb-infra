using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.ResponseModels;
using BTM.Domain.PayaSatnaAsyncTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{
    public class PayaSatnaAsyncReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.PayaSatnaAsync;

        public PayaSatnaAsyncReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxIdAndDueDate(string reqId, string trxId, string reqTrxId, PayaSatnaAsyncTransaction dbInsertModel, PayaSatnaAsyncTransaction dbModel, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to PayaSatnaAsyncRev ByTid:{trxId} And By DueDate:{dbInsertModel.TransactionDate}");

            var response = await _reverseHandler.SendRequestCoreByTidAndDueDate(reqId, reqTrxId, dbInsertModel.TransactionDate, QueueExecutorZoneManager.Deserialize(dbModel.RequestZone, dbModel.DestinationZone), "reverse-ct-request",
                _options.Core.Url.GetEndPointAddress(dbModel.EndPointAddress, _options.UseDbHost));
            var revResult = await CalcReverseResponse(reqId, trxId, response, dbInsertModel, dbModel);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse( string reqId, string trxId, string response, PayaSatnaAsyncTransaction dbInsertModel, PayaSatnaAsyncTransaction dbModel)
        {
            bool revResult = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(response))
                {
                    dynamic deserializeResponse = null;
                    await Policy<dynamic>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async cancellationToken => deserializeResponse = await response.XmlDeserialize<GeneralVO>())
                   .ExecuteAsync(async () => deserializeResponse = await response.XmlDeserialize<ACHSatnaRequestReturnResultVO>());

                    switch (deserializeResponse)
                    {
                        case ACHSatnaRequestReturnResultVO model:
                            {
                                dbInsertModel.ErrorCode = model?.RsCode;
                                dbInsertModel.Message = model?.AchSatnaRequestResultVOs?.ACHSatnaRequestResultVO?.ErrorMessage;
                                dbInsertModel.EndToEndId = model?.AchSatnaRequestResultVOs?.ACHSatnaRequestResultVO?.EndToEndId;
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.PayaSatnaAsync, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncCalcRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private PayaSatnaAsyncTransaction GetDbModel(PayaSatnaAsyncTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new PayaSatnaAsyncTransaction
            {
                TransactionId = transaction.TransactionId,
                TransactionType = TransactionKind.PayaSatnaAsyncReverse,
                SourceDepositNumber = transaction.SourceDepositNumber,
                TransactionDate = transaction.TransactionDate,
                IsAutoVerify = transaction.IsAutoVerify,
                Description = transaction.Description,
                TransactionBillNumber = transaction.TransactionBillNumber,
                Amount = transaction.Amount,
                CustomerNumber = transaction.CustomerNumber,
                DestinationIBAN = transaction.DestinationIBAN,
                ReceiverFullName = transaction.ReceiverFullName,
                NationalCode = transaction.NationalCode,
                EndToEndId = transaction.EndToEndId,
                FlowIndex = transaction.FlowIndex,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
            };
        }

        #endregion

        public async Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            (object ReverseObj, bool IsSuccess) revResult = (null, false);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PayaSatnaAsyncRev.V01 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                    var PayaSatnaAsyncTransactions = dc.PayaSatnaAsyncTransactions.Where(a => a.TransactionId == trxId);

                    if (!PayaSatnaAsyncTransactions.Any())
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V01 notExist Tid:{trxId}");
                        return revResult;
                    }

                    if (PayaSatnaAsyncTransactions.Any(a => a.TransactionType == TransactionKind.PayaSatnaAsyncReverse && a.IsSuccess))
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V01 already rev Tid:{trxId}");
                        return (PayaSatnaAsyncTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PayaSatnaAsyncReverse && a.IsSuccess), true);
                    }

                    var originalTrx = PayaSatnaAsyncTransactions.FirstOrDefault(a => a.TransactionType == TransactionKind.PayaSatnaAsync);

                    if (originalTrx != null)
                    {
                        var newTrx = GetDbModel(originalTrx);

                        revResult.IsSuccess = await DoReverseByTrxIdAndDueDate(reqId, trxId, reqTrxId, newTrx, originalTrx, token);
                        if (revResult.IsSuccess)
                            revResult.ReverseObj = newTrx;

                        newTrx.InsertDate = DateTime.Now;
                        newTrx.IsSuccess = revResult.IsSuccess;
                        await dc.PayaSatnaAsyncTransactions.AddAsync(newTrx);
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V01 not Found Tid:{trxId}");
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PayaSatnaAsyncRev.V01 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V01 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.PayaSatnaAsync);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to PayaSatnaAsyncRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                using (var dc = new TransactionsContext())
                {
                  var originalTrx = dc.PayaSatnaAsyncTransactions.FirstOrDefault(w => w.TransactionId == trxId);

                    if (originalTrx == null)
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V02 notExist Tid:{trxId}");
                        revResult.RsCode = 1108;
                        revResult.Message = "تراکنش یافت نشد";
                        return revResult;
                    }

                    if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                    {
                        _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V02 OriginalTrxUnSuccess SkipRev RsCode: {originalTrx.RsCode} - Tid: {trxId}");
                        revResult.IsSuccess = true;
                        revResult.SkipUnSuccessTrx = true;
                        return revResult;
                    }

                    var newTrx = GetDbModel(originalTrx);

                    revResult.IsSuccess = await DoReverseByTrxIdAndDueDate(reqId, trxId, reqTrxId, newTrx, originalTrx, token);

                    revResult.Message = newTrx.Message;
                    newTrx.InsertDate = DateTime.Now;
                    newTrx.IsSuccess = revResult.IsSuccess;
                    revResult.ReverseResult = revResult.IsSuccess ? PayaSatnaAsyncReverseResult.Set(newTrx) : null;
                    await dc.PayaSatnaAsyncTransactions.AddAsync(newTrx);
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - PayaSatnaAsyncRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - PayaSatnaAsyncRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }
    }
}
