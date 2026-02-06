using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS.ActiveMQ.State;
using BTM.Domain.AsyncRequests;
using BTM.Domain.Transactions;
using BTM.Domain.Transactions.Repositories;
using Confluent.Kafka;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Polly;
using Quartz.Util;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Persistense.EF.AsyncRequests;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Enums;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using TransactionState = ServiceBus.ApiGateway.Core.Business.Enums.TransactionState;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services
{
    public class EdghamTransactionQueryServices : IEdghamTransactionQueryServices
    {
        #region properties & constructors

        private ILogger _logger { get; }

        private readonly ITransactionQueryReposity _transactionReposity;
        private readonly IAsyncRequestQueryRepository _asyncRequestQueryRepository;
        private readonly ArchiveSqlContext archiveSqlContext;
        private readonly IConfiguration configuration;

        public EdghamTransactionQueryServices(
            ITransactionQueryReposity transactionReposity,
            IAsyncRequestQueryRepository asyncRequestQueryRepository,
            ArchiveSqlContext archiveSqlContext,
            IConfiguration configuration,
            ILogger<TransactionCommandServices> logger)
        {
            _transactionReposity = transactionReposity;
            _asyncRequestQueryRepository = asyncRequestQueryRepository;
            this.archiveSqlContext = archiveSqlContext;
            this.configuration = configuration;
            _logger = logger;
        }

        #endregion
        private (string message, object response, JObject jObject) GetAsyncResponseMessage(string result, string transactionId)
        {
            (string message, object response, JObject jObject) res = ("", new { IsSuccess = false, Message = "Unknown", RsCode = 0 }, new JObject());
            try
            {
                var responseBodies = result?.JsonDeserialize<ApiResultSuccess<object>>();
                if (JToken.Parse(responseBodies?.ResultData.ToJson()) is JArray)
                {
                    var responseBodies2 = result?.JsonDeserialize<ApiResultSuccess<List<JObject>>>();
                    var responseObject = responseBodies2?.ResultData?
                        .FirstOrDefault(r => r.Properties()
                                    .FirstOrDefault(p => p.Name.ToLowerInvariant() == "transactionid")?.Value.ToSafeString().ToLower() == transactionId.ToLower());

                    res = (responseObject["Message"].ToSafeString(), responseObject.ToJson().JsonDeserialize<object>(), responseObject);
                }
                else
                {
                    var responseBodies2 = result?.JsonDeserialize<ApiResultSuccess<JObject>>();
                    res = (responseBodies2.ResultData["Message"].ToSafeString(), responseBodies2.ResultData?.ToJson().JsonDeserialize<object>(), responseBodies2.ResultData);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, ex.Message, ex.StackTrace);
            }

            return res;
        }
        public async Task<ApiResult<EdghamTransactionStatusDTO>> GetEdghamStatus(TransactionSmallFilter model)
        {
            bool IsCheckArchiveContext = configuration.GetSection("IsCheckArchiveContext").Get<bool>();
            model.TransactionId = string.IsNullOrWhiteSpace(model.TransactionId) ? model.UID : model.TransactionId;

            _logger.LogInformation($"RId- {model.TransactionId} - Get EdghamTrx Status. IsCheckArchiveContext: {IsCheckArchiveContext.ToString()}");

            try
            {
                var transaction = await _transactionReposity.GetByTransactionAndItsDependenciesById(model.TransactionId, model.BypassTrxDate);

                if (transaction == null && IsCheckArchiveContext)
                {
                    _logger.LogInformation($"TransactionId: {model.TransactionId} - Fetch from sql");

                    transaction = await archiveSqlContext.Transactions
                        .Include(i => i.ChequeWithrawTransactions)
                        .Include(i => i.InstallmentPaymentTransactions)
                        .Include(i => i.IssueTransactions)
                        .Include(i => i.ReverseJobInfos)
                        .Include(i => i.PayaTransactions)
                        .Include(i => i.SatnaTransactions)
                        .FirstOrDefaultAsync(f => f.TransactionId == model.TransactionId);
                }

                AsyncRequest asyncRequest = null;
                if (transaction == null)
                {
                    asyncRequest = await _asyncRequestQueryRepository.GetByTrackerIdAsync(model.TransactionId) ?? (IsCheckArchiveContext ?
                        await archiveSqlContext.AsyncRequests.FirstOrDefaultAsync(a => a.TrackerId == model.TransactionId) : null);

                    if (asyncRequest != null)
                
                        if (asyncRequest.State != 1)
                            return await ApiResultSuccess<EdghamTransactionStatusDTO>.Create(new EdghamTransactionStatusDTO { TransactionStatus = TransactionStatus.InProgress.ToString() });
                        else
                        {
                            var asyncResponse = GetAsyncResponseMessage(asyncRequest.ResponseBody, model.TransactionId);
                            var rsCode = (asyncResponse.jObject?.Properties()?.SingleOrDefault(a => a.Name.ToLowerInvariant() == "rscode")?.Value.ToSafeInt()) ?? 0;

                            return await ApiResultFailed<EdghamTransactionStatusDTO>.Create(string.IsNullOrWhiteSpace(asyncResponse.message) ? "تراکنش یافت نشد" : asyncResponse.message, rsCode, new EdghamTransactionStatusDTO() { TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                        }

                    return await ApiResultFailed<EdghamTransactionStatusDTO>.Create("تراکنش یافت نشد", 1108, new EdghamTransactionStatusDTO() { TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }


                if (!string.IsNullOrWhiteSpace(transaction?.TrackerId) && asyncRequest == null)
                {
                    asyncRequest = await _asyncRequestQueryRepository.GetByTrackerIdAsync(model.TransactionId) ?? (IsCheckArchiveContext ?
                                      await archiveSqlContext.AsyncRequests.FirstOrDefaultAsync(a => a.TrackerId == model.TransactionId) : null);
                }

                string transactionStatus = "";

                switch (transaction.State)
                {
                    case TransactionState.Success:
                    case TransactionState.VerifyPending:
                    case TransactionState.Verified:

                        if (transaction.ReverseJobInfos.Count > 0)
                            transactionStatus = TransactionStatus.Reversing.ToString();
                        else
                            transactionStatus = TransactionStatus.Success.ToString();

                        break;

                    case TransactionState.Reversed:

                        if (asyncRequest == null)
                            transactionStatus = TransactionStatus.Reversed.ToString();
                        else if (asyncRequest.State == 1)
                            transactionStatus = TransactionStatus.Reversed.ToString();
                        else transactionStatus = TransactionStatus.InProgress.ToString();

                        break;
                    case TransactionState.InProgress:
                    case TransactionState.Contradiction:
                    case TransactionState.Initial:
                    case TransactionState.Unkown:

                        transactionStatus = TransactionStatus.InProgress.ToString();

                        break;

                    case TransactionState.Reversing:

                        if (asyncRequest == null || asyncRequest.State == 1)
                            transactionStatus = TransactionStatus.Reversing.ToString();
                        else
                            transactionStatus = TransactionStatus.InProgress.ToString();

                        break;

                    case TransactionState.Failed:

                        if (asyncRequest == null || asyncRequest.State == 1)
                            transactionStatus = TransactionStatus.UnSuccess.ToString();
                        else transactionStatus = TransactionStatus.InProgress.ToString();

                        break;
                    default:
                        transactionStatus = TransactionStatus.InProgress.ToString();
                        break;
                }

                var subTrx = new
                {
                    InsertDate = DateTime.Now,
                    TransactionCode = "",
                    Ref = ""
                };
                subTrx = null;

                if (transaction.IssueTransactions != null && transaction.IssueTransactions.Any())
                {
                    subTrx = transaction.IssueTransactions.Select(a => new
                    {
                        a.InsertDate,
                        a.TransactionCode,
                        Ref = ""
                    }).OrderByDescending(a => a.InsertDate)
                    .First();
                }

                else if (transaction.PayaTransactions != null && transaction.PayaTransactions.Any())
                {
                    subTrx = transaction.PayaTransactions.Select(a => new
                    {
                        a.InsertDate,
                        a.TransactionCode,
                        Ref = a.EndToEndId
                    }).OrderByDescending(a => a.InsertDate)
                     .First();
                }
                else if (transaction.SatnaTransactions != null && transaction.SatnaTransactions.Any())
                {
                    subTrx = transaction.SatnaTransactions.Select(a => new
                    {
                        a.InsertDate,
                        a.TransactionCode,
                        Ref = a.UserReferenceNumber
                    }).OrderByDescending(a => a.InsertDate)
                   .First();
                }
                else if (transaction.InstallmentPaymentTransactions != null && transaction.InstallmentPaymentTransactions.Any())
                {
                    subTrx = transaction.InstallmentPaymentTransactions.Select(a => new
                    {
                        a.InsertDate,
                        a.TransactionCode,
                        Ref = ""
                    }).OrderByDescending(a => a.InsertDate)
                   .First();
                }
                else if (transaction.ChequeWithrawTransactions != null && transaction.ChequeWithrawTransactions.Any())
                {

                    subTrx = transaction.ChequeWithrawTransactions.Select(a => new
                    {
                        a.InsertDate,
                        a.TransactionCode,
                        Ref = ""
                    }).OrderByDescending(a => a.InsertDate)
                 .First();
                }

                if (subTrx == null)
                    return await ApiResultSuccess<EdghamTransactionStatusDTO>.Create(new EdghamTransactionStatusDTO { TransactionCode = "", TransactionDate = transaction.InsertDate, TransactionStatus = transactionStatus });

                if (!string.IsNullOrWhiteSpace(transaction.TrackerId) && transactionStatus == TransactionStatus.UnSuccess.ToString())
                {
                    var trxResponse = transaction.ResponseBody?.JsonDeserialize<ApiResult<Null>>();
                    return await ApiResultFailed<EdghamTransactionStatusDTO>.Create(trxResponse == null ? "خطا در پردازش تراکنش در سیستم بانکی" : trxResponse.Message, trxResponse.RsCode, new EdghamTransactionStatusDTO() { TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }

                return await ApiResultSuccess<EdghamTransactionStatusDTO>.Create(new EdghamTransactionStatusDTO { TransactionCode = subTrx.TransactionCode, TransactionDate = subTrx.InsertDate, TransactionStatus = transactionStatus, TransactionRefNumber = subTrx.Ref });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {model.TransactionId} -" + ex.Message);
                return await ApiResultFailed<EdghamTransactionStatusDTO>.Create();
            }

        }

        public async Task<ApiResult<IEnumerable<EdghamTransactionPeriodDTO>>> GetEdghamTransactionReport(EdghamTransactionReportFilter model)
        {
            var tracker = Guid.NewGuid().ToString().Replace("-", "");
            _logger.LogInformation($"RId- {tracker} - Get Edgham Trx Rep.");

            try
            {
                if (model.FromDateTime > model.ToDateTime)
                    return await ApiResultFailed<IEnumerable<EdghamTransactionPeriodDTO>>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);

                var transactionList = await _transactionReposity.GetTransactionAndChildrenByDate(model.ClientId, model.FromDateTime, model.ToDateTime, model.BypassTrxDate);

                if (transactionList != null && transactionList.Any())
                {
                    var result = Set(transactionList);

                    //String.Join(Environment.NewLine, result.Select(x => x.ToString()).ToArray())
                    return await ApiResultSuccess<IEnumerable<EdghamTransactionPeriodDTO>>.Create(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {tracker} -" + ex.Message);
                return await ApiResultFailed<IEnumerable<EdghamTransactionPeriodDTO>>.Create();
            }

            return await ApiResultFailed<IEnumerable<EdghamTransactionPeriodDTO>>.Create("تراکنش یافت نشد", 1108);
        }

        #region private methods
        private List<EdghamTransactionPeriodDTO> Set(List<Transaction> models)
        {
            if (models == null || !models.Any())
                return null;

            var result = new List<EdghamTransactionPeriodDTO>();
            foreach (var model in models)
            {
                if (model.IssueTransactions != null && model.IssueTransactions.Any())
                    SetIssueModel(model, result);
                else if (model.InstallmentPaymentTransactions != null && model.InstallmentPaymentTransactions.Any())
                    SetInstallmentModel(model, result);
                else if (model.ChequeWithrawTransactions != null && model.ChequeWithrawTransactions.Any())
                    SetChequeWithrawModel(model, result);
            }
            return result;
        }

        private void SetIssueModel(Transaction model, List<EdghamTransactionPeriodDTO> result)
        {
            bool successReverse = false;
            //Check Success Reverse Transaction
            if (model.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse))
            {
                var itemOriginal = model.IssueTransactions.LastOrDefault(l => l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                //Check Exists Success Transaction 
                if (itemOriginal != null)
                    result.Add(SetSingleModel(itemOriginal.TransactionId, itemOriginal.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.REVERSED, itemOriginal.TotalAmount.ToZeroDefault()));
                else
                {
                    //TimeOut Transaction but Success Reverse
                    var item = model.IssueTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                    if (item != null)
                        result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.TotalAmount.ToZeroDefault()));
                }
                var itemReverse = model.IssueTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.IssueDocumentReverse);
                result.Add(SetSingleModel(itemReverse.TransactionId, itemReverse.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.SUCCESS, itemReverse.TotalAmount.ToZeroDefault()));

                successReverse = true;
            }
            //Check Success  Transaction
            else if (model.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocument))
            {
                var item = model.IssueTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.SUCCESS, item.TotalAmount.ToZeroDefault()));
            }
            else
            {
                //Failed Transaction
                var item = model.IssueTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.IssueDocument);
                if (item != null)
                    result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.TotalAmount.ToZeroDefault()));
            }
            //Check Failed Reverse Transaction
            if (!successReverse && model.IssueTransactions.Any(a => !a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse))
            {
                var item = model.IssueTransactions.Last(l => !l.IsSuccess && l.TransactionType == TransactionKind.IssueDocumentReverse);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.FAILED, item.TotalAmount.ToZeroDefault()));
            }
        }

        private void SetInstallmentModel(Transaction model, List<EdghamTransactionPeriodDTO> result)
        {
            bool successReverse = false;
            //Check Success Reverse Transaction
            if (model.InstallmentPaymentTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPaymentReverse))
            {
                var itemOriginal = model.InstallmentPaymentTransactions.LastOrDefault(l => l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                //Check Exists Success Transaction 
                if (itemOriginal != null)
                    result.Add(SetSingleModel(itemOriginal.TransactionId, itemOriginal.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.REVERSED, itemOriginal.Amount.ToZeroDefault()));
                else
                {
                    //TimeOut Transaction but Success Reverse
                    var item = model.InstallmentPaymentTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                    if (item != null)
                        result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
                }
                var itemReverse = model.InstallmentPaymentTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPaymentReverse);
                result.Add(SetSingleModel(itemReverse.TransactionId, itemReverse.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.SUCCESS, itemReverse.Amount.ToZeroDefault()));

                successReverse = true;
            }
            //Check Success  Transaction
            else if (model.InstallmentPaymentTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPayment))
            {
                var item = model.InstallmentPaymentTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.SUCCESS, item.Amount.ToZeroDefault()));
            }
            else
            {
                //Failed Transaction
                var item = model.InstallmentPaymentTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPayment);
                if (item != null)
                    result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
            }
            //Check Failed Reverse Transaction
            if (!successReverse && model.InstallmentPaymentTransactions.Any(a => !a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPaymentReverse))
            {
                var item = model.InstallmentPaymentTransactions.Last(l => !l.IsSuccess && l.TransactionType == TransactionKind.InstallmentPaymentReverse);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
            }
        }

        private void SetChequeWithrawModel(Transaction model, List<EdghamTransactionPeriodDTO> result)
        {
            bool successReverse = false;
            //Check Success Reverse Transaction
            if (model.ChequeWithrawTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithrawReverse))
            {
                var itemOriginal = model.ChequeWithrawTransactions.LastOrDefault(l => l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                //Check Exists Success Transaction 
                if (itemOriginal != null)
                    result.Add(SetSingleModel(itemOriginal.TransactionId, itemOriginal.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.REVERSED, itemOriginal.Amount.ToZeroDefault()));
                else
                {
                    //TimeOut Transaction but Success Reverse
                    var item = model.ChequeWithrawTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                    if (item != null)
                        result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
                }
                var itemReverse = model.ChequeWithrawTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithrawReverse);
                result.Add(SetSingleModel(itemReverse.TransactionId, itemReverse.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.SUCCESS, itemReverse.Amount.ToZeroDefault()));

                successReverse = true;
            }
            //Check Success  Transaction
            else if (model.ChequeWithrawTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithraw))
            {
                var item = model.ChequeWithrawTransactions.Last(l => l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.SUCCESS, item.Amount.ToZeroDefault()));
            }
            else
            {
                //Failed Transaction
                var item = model.ChequeWithrawTransactions.LastOrDefault(l => !l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithraw);
                if (item != null)
                    result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.ORIGINAL, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
            }
            //Check Failed Reverse Transaction
            if (!successReverse && model.ChequeWithrawTransactions.Any(a => !a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithrawReverse))
            {
                var item = model.ChequeWithrawTransactions.Last(l => !l.IsSuccess && l.TransactionType == TransactionKind.ChequeWithrawReverse);
                result.Add(SetSingleModel(item.TransactionId, item.InsertDate, EdghamServiceType.REVERSE, EdghamTransactionStatus.FAILED, item.Amount.ToZeroDefault()));
            }
        }

        private EdghamTransactionPeriodDTO SetSingleModel(string tid, DateTime tranDateTime, EdghamServiceType serviceType, EdghamTransactionStatus transactionType, string amount)
        {
            return new EdghamTransactionPeriodDTO
            {
                UID = tid,
                ServiceType = serviceType.ToString(),
                Status = transactionType.ToString(),
                Date = new PersianDateTimeHelper(tranDateTime).ToString("yyyyMMdd"),
                Amount = amount + ".00"
            };
        }

        //private override string ToString()
        //{
        //    return $"{UID},{ServiceType},{Status},{Date},{Amount}";
        //}

        private enum EdghamServiceType
        {
            ORIGINAL, REVERSE
        }

        private enum EdghamTransactionStatus
        {
            SUCCESS, REVERSED, FAILED
        }
        #endregion
    }
}
