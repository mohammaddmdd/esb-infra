using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.GeneralModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using DepositStateChangesTransaction = ServiceBus.ApiGateway.BTM.Models.DepositStateChangesTransaction;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using PayaTransaction = ServiceBus.ApiGateway.BTM.Models.PayaTransaction;

namespace ServiceBus.ApiGateway.BTM.Controller
{
    [Route("BTM/Report")]
    [ApiController]
    public class ReportController : BaseApiController
    {
        private readonly Options _options;
        public ReportController(TransactionsContext context, ILogger<ReportController> logger, IOptions<Options> options) : base(context, logger)
        {
            _options = options.Value;
        }

        [Route("AsyncReqReport")]
        [HttpPost]
        public async Task<ApiResult<object>> AsyncReqReport(AsyncRequestBasicModel model)
        {
            logger.LogInformation($"TrackerId- {model?.TrackerId} - Start Get AsyncReqReport");
            ApiResult<object> result = null;
            try
            {
                var dbModel = await Context.AsyncRequests.FirstOrDefaultAsync(a => a.TrackerId == model.TrackerId);
                if (dbModel != null)
                {
                    if (dbModel.State == 1)
                    {
                        var responseBody = dbModel.ResponseBody?.DecryptText(_options.Esb.SymmetricKey)?.JsonDeserialize<object>();
                        result = await ApiResultSuccess<object>.Create(responseBody);
                    }
                    else
                    {
                        var trxIds = dbModel.TransactionIds.SplitString(",");
                        var transactions =await Context.Transactions.Where(a => trxIds.Any(b => b == a.TransactionId)).ToListAsync();

                        var responseObject = new List<AsyncRequestUnCompleteReportModel>();

                        foreach (var tid in trxIds)
                        {
                            var body = transactions.FirstOrDefault(f => f.TransactionId == tid && f.RequestId.SplitString("_")[0] == dbModel.RequestId)?.ResponseBody;
                            if (string.IsNullOrEmpty(body))
                                responseObject.Add(new AsyncRequestUnCompleteReportModel
                                {
                                    TransactionId = tid,
                                    Response = new EsbResponseBasicModel
                                    {
                                        IsSuccess = false,
                                        Message = "عملیات در حال انجام می باشد",
                                        RsCode = 2328
                                    }
                                });
                            else
                                responseObject.Add(new AsyncRequestUnCompleteReportModel { TransactionId = tid, Response = body.JsonDeserialize<object>() });
                        }

                        var responseBody = new EsbResponseModel
                        {
                            IsSuccess = false,
                            Message = "عملیات در حال انجام می باشد",
                            RsCode = 2328,
                            ResultData = responseObject
                        };

                        result = await ApiResultSuccess<object>.Create(responseBody);
                    }
                }
                else
                    result = await ApiResultFailed<object>.Create("تراکنش یافت نشد", 1108);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"TrackerId- {model?.TrackerId} - {ex.Message}");
                result = await ApiResultFailed<object>.Create(ex.Message);
            }
            logger.LogInformation($"TrackerId- {model?.TrackerId} - End AsyncReqReport Res:{result?.RsCode}");
            return result;
        }

        [Route("InquiryTransactionStatus")]
        [HttpPost]
        public async Task<ApiResult<bool>> InquiryTransactionStatus(BaseFilter model)
        {
            logger.LogInformation($"RId-{model.TransactionId}- Inquiry Trx Status");

            ApiResult<bool> result = null;
            try
            {
                var transaction = await Context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == model.TransactionId);
                if (Context != null)
                {
                    if ((transaction.PayaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.Paya) &&
                        !transaction.PayaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.PayaReverse))
                        ||
                        (transaction.SatnaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.Satna) &&
                         !transaction.SatnaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.SatnaReverse))
                        ||
                        (transaction.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocument) &&
                         !transaction.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse)))
                        result = await ApiResultSuccess<bool>.Create(true);
                    else
                        result = await ApiResultFailed<bool>.Create();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.TransactionId}- " + ex.Message);
                result = await ApiResultFailed<bool>.Create(ex.Message);
            }
            logger.LogInformation($"RId-{model.TransactionId}- Res: {result?.ResultData}.");

            return result;
        }

        [Route("GetFilteredPayaTransactionList")]
        [HttpPost]
        public async Task<ApiResult<List<PayaTransaction>>> GetFilteredPayaTransactionList(PayaTransactionFilter model)
        {
            logger.LogInformation($"RId-{model.RequestId}- Get Paya Trx");

            ApiResult<List<PayaTransaction>> result = null;
            try
            {
                var queryableTransaction = Context.PayaTransactions.AsQueryable();
                if (model.EndToEndIds.Any())
                    queryableTransaction = queryableTransaction.Where(x => model.EndToEndIds.Contains(x.EndToEndId));
                if (model.ReferenceNumbers.Any())
                    queryableTransaction = queryableTransaction.Where(x => model.ReferenceNumbers.Contains(x.ShaparakReferenceNumber));
                if (model.TrackingNumbers.Any())
                    queryableTransaction = queryableTransaction.Where(x => model.TrackingNumbers.Contains(x.ShaparakTrackingNumber));
                if (model.SourceIbans.Any())
                    queryableTransaction = queryableTransaction.Where(x => model.SourceIbans.Contains(x.SourceDepositNumber));
                if (model.DestinationIbans.Any())
                    queryableTransaction = queryableTransaction.Where(x => model.DestinationIbans.Contains(x.DestinationIBAN));

                if (!string.IsNullOrEmpty(model.FromAmount))
                    queryableTransaction = queryableTransaction.Where(x => Convert.ToInt64(x.Amount) >= Convert.ToInt64(model.FromAmount));
                if (!string.IsNullOrEmpty(model.ToAmount))
                    queryableTransaction = queryableTransaction.Where(x => Convert.ToInt64(x.Amount) <= Convert.ToInt64(model.ToAmount));

                if (!string.IsNullOrEmpty(model.TransferType))
                    queryableTransaction = queryableTransaction.Where(x => (int)x.TransactionType == Convert.ToInt32(model.TransferType));

                if (model.FromRegistrationDate != null)
                    queryableTransaction = queryableTransaction.Where(x => x.InsertDate >= model.FromRegistrationDate);
                if (model.ToRegistrationDate != null)
                    queryableTransaction = queryableTransaction.Where(x => x.InsertDate <= model.ToRegistrationDate);

                if (model.FromTransferDate != null)
                    queryableTransaction = queryableTransaction.Where(x => x.ActivationDateTime >= model.FromTransferDate);
                if (model.ToTransferDate != null)
                    queryableTransaction = queryableTransaction.Where(x => x.ActivationDateTime <= model.ToTransferDate);

                var transaction = queryableTransaction.Include(x => x.Transaction).ToList();

                if (transaction.Count > 0)
                {
                    transaction.Where(x => !x.IsDirectVerify.HasValue).ToList().ForEach(x => x.IsDirectVerify = false);
                    result = await ApiResultSuccess<List<PayaTransaction>>.Create(transaction);
                }
                else
                    result = await ApiResultSuccess<List<PayaTransaction>>.Create(transaction, "رکوردی یافت نشد", 1122);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                result = await ApiResultFailed<List<PayaTransaction>>.Create(ex.Message);
            }
            logger.LogInformation($"RId-{model.RequestId}- Get Paya Trx finished. Res: {result.ResultData}.");

            return result;
        }

        [Route("GetTransferCardToCardTransaction")]
        [HttpPost]
        public async Task<ApiResult<List<SmallDomainTransferCardTransaction>>> GetTransferCardToCardTransaction(TransferCardFilter model)
        {
            logger.LogInformation($"RId-{model.RequestId}- Inquiry Trx TransferCard");

            ApiResult<List<SmallDomainTransferCardTransaction>> result = null;
            try
            {
                if (string.IsNullOrEmpty(model.TransactionId) && string.IsNullOrEmpty(model.ApprovalCode))
                {
                    logger.LogWarning($"RId-{model.RequestId}- TransactionId and ApprovalCode is null");
                    return await ApiResultFailed<List<SmallDomainTransferCardTransaction>>.Create();
                }

                var query = Context.TransferCardTransactions
                    .Where(a => model.TransactionTypes.Contains((int)a.TransactionType));

                if (!string.IsNullOrWhiteSpace(model.ApprovalCode))
                    query = query.Where(a => a.ApprovalCode == model.ApprovalCode);
                if (!string.IsNullOrWhiteSpace(model.TransactionId))
                    query = query.Where(a => a.TransactionId == model.TransactionId);
                if (model.CheckSuccessStatus)
                    query = query.Where(a => a.IsSuccess);

                var transactions = await query.ToListAsync();

                if (transactions != null && transactions.Any())
                    result = await ApiResultSuccess<List<SmallDomainTransferCardTransaction>>.Create(transactions.Select(SmallDomainTransferCardTransaction.Set).ToList());
                else
                    result = await ApiResultFailed<List<SmallDomainTransferCardTransaction>>.Create("تراکنش یافت نشد", 1108);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.RequestId}- " + ex.Message);
                result = await ApiResultFailed<List<SmallDomainTransferCardTransaction>>.Create(ex.Message);
            }

            logger.LogInformation($"RId-{model.RequestId}- Inquiry Trx TransferCard finished. Res: {result.ResultData}");
            return result;
        }

        [Route("GetBlockedDepositDetails")]
        [HttpPost]
        public async Task<ApiResult<DepositStateChangesTransaction>> GetBlockDepositDetails(AhkamTransactionFilterModel model)
        {
            logger.LogInformation($"RId-{model.RequestId}- Inquiry Trx AhkamBlockDepositTransaction");
            ApiResult<DepositStateChangesTransaction> result = null;

            try
            {

                var query = await Context.DepositStateChangesTransaction.Where(d => d.BlockLetterNumber == model.LetterNumber &&
                                d.AccountNumber == model.AccountNumber &&
                                d.PersonCode == model.PersonCode && d.IsSuccess && d.TransactionType == TransactionKind.BlockDeposit).FirstOrDefaultAsync();

                if (query == null)
                    result = await ApiResultFailed<DepositStateChangesTransaction>.Create("تراکنش یافت نشد.", 1108);
                else
                    result = await ApiResultSuccess<DepositStateChangesTransaction>.Create(query);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.RequestId}- " + ex.Message);
                result = await ApiResultFailed<DepositStateChangesTransaction>.Create(ex.Message);
            }


            logger.LogInformation($"RId-{model.RequestId}- Inquiry Trx AhkamBlockDepositTransaction finished. Res: {result.ResultData}");
            return result;
        }
    }
}