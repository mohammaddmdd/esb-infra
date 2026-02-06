using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.ResponseModels;
using BTM.Domain.OpeningLongTermDepositTransactions;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class OpeningLongTermDepositReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        public TransactionKind TransactionKind => TransactionKind.OpeningLongTermDeposit;

        public OpeningLongTermDepositReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
        }

        #region PrivateMethods

        private async Task<bool> DoReverseByTrxId(string reqId, string trxId, string reqTrxId, OpeningLongTermDepositTransaction newTrx, OpeningLongTermDepositTransaction originalTrx, string token)
        {
            _logger.LogInformation($"RId- {reqId} - Try to OpeningLongTermDepositRev ByTid:{trxId}");

            var metaData = originalTrx.MetaData?
                    .ToSafeString()
                    .DecryptText(_options.Esb.SymmetricKey)?
                    .JsonDeserialize<MetaData>();

            if (!string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("AccessTokenSentFromGeneralReverse.");
                metaData.AccessToken = token;
            }
            var response = await _reverseHandler.SendRequestCoreByTid(reqId, reqTrxId, QueueExecutorZoneManager.Deserialize(originalTrx.RequestZone, originalTrx.DestinationZone), "reverse-open-deposit",
                _options.Core.Url.GetEndPointAddress(originalTrx.EndPointAddress, _options.UseDbHost), "", metaData);
            var revResult = await CalcReverseResponse(reqId, reqTrxId, response, newTrx, originalTrx);
            return revResult;
        }

        private async Task<bool> CalcReverseResponse(string reqId, string trxId, string response, OpeningLongTermDepositTransaction dbInsertModel, OpeningLongTermDepositTransaction dbModel)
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
                        .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<OpeningLongTermDepositReverseResponseModel>());

                    switch (serializedResult)
                    {
                        case OpeningLongTermDepositReverseResponseModel model:
                            {

                                dbInsertModel.ErrorCode = model?.ReverseOpenDepositVO?.RsCode;
                                dbInsertModel.Message = model?.ReverseOpenDepositVO?.ErrorMessage;
                                dbInsertModel.TransactionCode = model?.ReverseOpenDepositVO?.TransactionCode;
                                dbInsertModel.DepositNumber = model?.ReverseOpenDepositVO?.DepositNumber;
                                dbInsertModel.Iban = model?.ReverseOpenDepositVO?.DepositIban;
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

                var serviceCallValidate = _processServiceCall.IsSuccess(reqId, _options.Job.ReverseJobInfo.OpeningLongTermDeposit, dbInsertModel.ErrorCode, dbModel.InsertDate);
                revResult = serviceCallValidate.IsSuccess;
                dbInsertModel.RsCode = serviceCallValidate.RsCode;
                dbInsertModel.IsSuccess = revResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - Tid:{trxId} -" + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - OpeningLongTermDepositRev Tid:{trxId} - res:{revResult}");

            return revResult;
        }

        private OpeningLongTermDepositTransaction GetDbModel(OpeningLongTermDepositTransaction transaction)
        {
            if (transaction == null)
                return null;
            return new OpeningLongTermDepositTransaction
            {
                TransactionType = TransactionKind.OpeningLongTermDepositReverse,
                FlowIndex = transaction.FlowIndex,
                TransactionId = transaction.TransactionId,
                RequestZone = transaction.RequestZone,
                DestinationZone = transaction.DestinationZone,
                CreateDateTime = transaction.CreateDateTime,
                BaseDateTime = transaction.BaseDateTime,
                ErrorCode = transaction.ErrorCode,
                CustomerNumber = transaction.CustomerNumber,
                DeposType = transaction.DeposType,
                SourceDeposit = transaction.SourceDeposit,
                DestDeposit = transaction.DestDeposit,
                Amount = transaction.Amount,
                PayaTransactionId = transaction.PayaTransactionId,
                DepositNumber = transaction.DepositNumber,
                Iban = transaction.Iban,
                EndToEndId = transaction.EndToEndId,
                TransactionCode = transaction.TransactionCode,
                MetaData = transaction.MetaData,
            };
        }

        #endregion

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public async Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            var revResult = new DoReverseResult(TransactionKind.OpeningLongTermDepositReverse);
            try
            {
                _logger.LogInformation($"RId- {reqId} - Try to OpeningLongTermDepositRev.V02 Tid:{trxId} - RTid:{reqTrxId}");

                await using var dc = new TransactionsContext();
                var originalTrx = dc.OpeningLongTermDepositTransactions.FirstOrDefault(w => w.RequestId == reqId && w.TransactionId == trxId);

                if (originalTrx == null)
                {
                    _logger.LogInformation($"RId- {reqId} - OpeningLongTermDepositRev.V02 notExist Tid:{trxId}");
                    revResult.RsCode = 1108;
                    revResult.Message = "تراکنش یافت نشد";
                    return revResult;
                }

                var payatrx = dc.Transactions.FirstOrDefault(t => t.TransactionId == originalTrx.PayaTransactionId);

                if (payatrx != null && !(payatrx.State == TransactionState.Reversed || payatrx.State == TransactionState.Failed))
                {
                    _logger.LogInformation($"RId- {reqId} - OpeningLongTermDepositRev.V02 Paya is {payatrx.State.ToString()} PayaTid:{payatrx.TransactionId}, State: {payatrx.State.ToString()}");
                    revResult.RsCode = 2935;
                    revResult.Message = "خطای سیستمی در فرآیند لغو رخ داده است";
                    return revResult;
                }

                if (!originalTrx.IsSuccess && _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.All(a => a != originalTrx.RsCode))
                {
                    _logger.LogInformation($"RId- {reqId} - OpeningLongTermDepositRev.V02 OriginalTrxUnSuccess SkipRev RsCode:{originalTrx.RsCode} - Tid:{trxId}");
                    revResult.IsSuccess = true;
                    revResult.SkipUnSuccessTrx = true;
                    return revResult;
                }

                var newTrx = GetDbModel(originalTrx);

                revResult.IsSuccess = await DoReverseByTrxId(reqId, trxId, reqTrxId, newTrx, originalTrx, token);
                revResult.Message = newTrx.Message;
                newTrx.InsertDate = DateTime.Now;
                newTrx.IsSuccess = revResult.IsSuccess;
                revResult.ReverseResult = revResult.IsSuccess ?
                                        new OpeningLongTermDepositReverseResult
                                        {
                                            IsSuccess = revResult.IsSuccess,
                                            Message = newTrx.Message,
                                            RsCode = newTrx.RsCode,
                                            TransactionDate = DateTime.Now,
                                            TransactionKind = TransactionKind.OpeningLongTermDepositReverse
                                        }
                                        : null;
                await dc.OpeningLongTermDepositTransactions.AddAsync(newTrx);
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                revResult.IsSuccess = false;
                _logger.LogError(ex, $"RId- {reqId} - OpeningLongTermDepositRev.V02 Tid:{trxId} - RTid:{reqTrxId} - " + ex.Message);
            }

            _logger.LogInformation($"RId- {reqId} - OpeningLongTermDepositRev.V02 RTid:{reqTrxId} Res: {revResult.IsSuccess}");

            return revResult;
        }


    }
}