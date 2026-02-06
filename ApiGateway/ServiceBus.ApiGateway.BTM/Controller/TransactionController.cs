using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.GeneralModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using Transaction = ServiceBus.ApiGateway.BTM.Models.Transaction;

namespace ServiceBus.ApiGateway.BTM.Controller
{
    [Route("BTM/[controller]")]
    [ApiController]
    public class TransactionController : BaseApiController
    {
        private readonly IGeneralReverseManager _reverseManager;
        private readonly Options _options;

        public TransactionController(TransactionsContext context, ILogger<TransactionController> logger, IGeneralReverseManager reverseManager, IOptions<Options> options) : base(context, logger)
        {
            _reverseManager = reverseManager;
            _options = options.Value;
        }

        [Route("GetOrInsertVer01")]
        [HttpPost]
        public async Task<ApiResult<TransactionSmallViewModel>> GetOrInsertVer01(TransactionSmallInsertOrUpdateModel model)
        {
            logger.LogInformation($"RId- {model.RequestId} - Ver01 Get Or Insert TrxId {model.TransactionId}");

            ApiResult<TransactionSmallViewModel> result;
            TransactionSmallViewModel resultModel = null;
            try
            {
                var transaction = new Transaction
                {
                    TransactionId = model.TransactionId,
                    RequestId = model.RequestId,
                    InsertDate = model.InsertDate == DateTime.MinValue ? DateTime.Now : model.InsertDate,
                    ClientId = model.ClientId,
                    State = model.State,
                    ModuleApiId = model.ModuleApiId
                };

                bool insertNotExistTrx = true;
                var trxPart = model.TransactionId.SplitString("-").ToList();
                switch (trxPart.Count)
                {
                    case 3:
                        {
                            insertNotExistTrx = await ThreePartTrxInsert(model.TransactionId);
                            if (!insertNotExistTrx)
                            {
                                logger.LogInformation($"RId- {model.RequestId} -Ver01 Delay 3 part Trx Exist DB {model.TransactionId}.");
                                await Task.Delay(_options.Btm.ExistsTrxIdDelayShowResult);
                            }
                            break;
                        }
                    case 4:
                        {
                            if (trxPart[2].ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime)
                            {
                                logger.LogInformation($"RId- {model.RequestId} -Ver01 4 part Trx Archive in {_options.Btm.TrxArchiveDateTime} - {model.TransactionId}.");
                                resultModel = TransactionSmallViewModel.SetFailed(model, 1984); //تاریخ تراکنش نا معتبر است
                            }
                            break;
                        }
                    default:
                        resultModel = TransactionSmallViewModel.SetFailed(model, 1418); //شماره تراکنش نامعتبر است
                        break;
                }


                if (resultModel == null)
                {
                    if (insertNotExistTrx && await Insert(transaction))
                    {
                        model.InsertDate = transaction.InsertDate;
                        resultModel = TransactionSmallViewModel.Set(model);
                        logger.LogInformation($"RId- {model.RequestId} -Ver01 Insert to DB {model.TransactionId}.");
                    }
                    else
                    {
                        transaction = await Context.Transactions.FirstOrDefaultAsync(f => f.TransactionId == model.TransactionId);
                        if (transaction != null)
                        {
                            resultModel = GetTransactionSmallModelFromTransaction(transaction, 0, null);
                            logger.LogInformation($"RId- {model.RequestId} -Ver01 Trx Exist in DB {model.TransactionId}.");
                        }
                        else
                            throw new Exception("Trx not Found");
                    }
                }
                result = await ApiResultSuccess<TransactionSmallViewModel>.Create(resultModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.RequestId} - Ver01 TrxId {model.TransactionId} -" + ex.Message);
                result = await ApiResultFailed<TransactionSmallViewModel>.Create(ex.Message);
            }
            logger.LogInformation($"RId- {model.RequestId} - Ver01 TrxId {model.TransactionId} - RsCode:{result?.ResultData?.RsCode}");

            return result;
        }

        [Route("GetOrInsertVer02")]
        [HttpPost]
        public async Task<ApiResult<TransactionSmallViewModel>> GetOrInsertVer02(TransactionSmallInsertOrUpdateModel model)
        {
            logger.LogInformation($"RId- {model.RequestId} - Ver02 Get Or Insert TrxId {model.TransactionId}");

            ApiResult<TransactionSmallViewModel> result;
            TransactionSmallViewModel resultModel = null;
            var watcher = new Stopwatch();
            try
            {
                var transaction = new Transaction
                {
                    TransactionId = model.TransactionId,
                    RequestId = model.RequestId,
                    InsertDate = model.InsertDate == DateTime.MinValue ? DateTime.Now : model.InsertDate,
                    ClientId = model.ClientId,
                    State = model.State,
                    ModuleApiId = model.ModuleApiId
                };

                bool insertNotExistTrx = true;
                var trxPart = model.TransactionId.SplitString("-").ToList();
                switch (trxPart.Count)
                {
                    case 3:
                        {
                            insertNotExistTrx = await ThreePartTrxInsert(model.TransactionId);
                            if (!insertNotExistTrx)
                            {
                                logger.LogInformation($"RId- {model.RequestId} -Ver02 Delay 3 part Trx Exist DB {model.TransactionId}.");
                                await Task.Delay(_options.Btm.ExistsTrxIdDelayShowResult);
                            }
                            break;
                        }
                    case 4:
                        {
                            if (trxPart[2].ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime)
                            {
                                logger.LogInformation($"RId- {model.RequestId} - Ver02 4 part Trx Archive in {_options.Btm.TrxArchiveDateTime} - {model.TransactionId}.");
                                resultModel = TransactionSmallViewModel.SetFailed(model, 1984); //تاریخ تراکنش نا معتبر است
                            }
                            break;
                        }
                    default:
                        resultModel = TransactionSmallViewModel.SetFailed(model, 1418); //شماره تراکنش نامعتبر است
                        break;
                }

                if (resultModel == null)
                {
                    if (insertNotExistTrx && await Insert(transaction))
                    {
                        model.InsertDate = transaction.InsertDate;
                        resultModel = TransactionSmallViewModel.Set(model);
                        logger.LogInformation($"RId- {model.RequestId} -Ver02 Insert to DB {model.TransactionId}.");
                    }
                    else
                    {
                        watcher.Start();
                        try
                        {
                            if (_options.Btm.TransactionLockTime > 0)
                                await SemaphorSlimHelper.Trigger.LockAsync(TimeSpan.FromMilliseconds(_options.Btm.TransactionLockTime));
                            else
                                await SemaphorSlimHelper.Trigger.LockAsync();

                            logger.LogInformation($"RId- {model.RequestId} -Ver02 Trx Exist in DB {model.TransactionId}.");
                            resultModel = await Update(model);
                        }
                        catch (Exception ex)
                        {
                            watcher.Stop();
                            logger.LogError(ex, $"RId- {model.RequestId} -Ver02 TrxId Release Time:{watcher.ElapsedMilliseconds} ms");
                            throw;
                        }
                        finally
                        {
                            SemaphorSlimHelper.Trigger.SafeRelease();
                        }
                        watcher.Stop();
                        logger.LogInformation($"RId- {model.RequestId} -Ver02 TrxId Release Time:{watcher.ElapsedMilliseconds} ms");
                    }
                }

                result = await ApiResultSuccess<TransactionSmallViewModel>.Create(resultModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.RequestId} - Ver02 TrxId {model.TransactionId} -" + ex.Message);
                result = await ApiResultFailed<TransactionSmallViewModel>.Create(ex.Message);
            }
            logger.LogInformation($"RId- {model.RequestId} - Ver02 TrxId {model.TransactionId} - RsCode:{result?.ResultData?.RsCode}");

            return result;
        }

        [Route("CheckExistsById")]
        [HttpPost]
        public async Task<ApiResult<TransactionSmallViewModel>> CheckExistsByTransactionId(BaseTransaction model)
        {
            logger.LogInformation($"RId-{model.RequestId}- Check Exists TrxId {model.TransactionId}");

            ApiResult<TransactionSmallViewModel> result;
            TransactionSmallViewModel resultModel;
            try
            {
                var transaction = await Context.Transactions.FirstOrDefaultAsync(f => f.TransactionId == model.TransactionId);
                if (transaction != null)
                    resultModel = GetTransactionSmallModelFromTransaction(transaction, 0, null);
                else
                {
                    resultModel = new TransactionSmallViewModel
                    {
                        TransactionId = model.TransactionId,
                        RequestId = model.RequestId,
                        ClientId = model.ClientId,
                        RsCode = 1055
                    };
                }

                result = await ApiResultSuccess<TransactionSmallViewModel>.Create(resultModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId-{model.RequestId}- TrxId {model.TransactionId}" + ex.Message);
                result = await ApiResultFailed<TransactionSmallViewModel>.Create();
            }
            logger.LogInformation($"RId-{model.RequestId} - TrxId {model.TransactionId} - RsCode: {result?.ResultData?.RsCode}");

            return result;
        }

        [Route("GetEdghamStatus")]
        [HttpPost]
        public async Task<ApiResult<EdghamTransactionStatusModel>> GetEdghamStatus(SearchTransactionModel model)
        {
            model.TransactionId = string.IsNullOrWhiteSpace(model.TransactionId) ? model.UID : model.TransactionId;

            logger.LogInformation($"RId- {model.TransactionId} - Get EdghamTrx Status.");

            try
            {
                var transaction = await Context.Transactions
                    .Include(i => i.ChequeWithrawTransactions)
                    .Include(i => i.InstallmentPaymentTransactions)
                    .Include(i => i.IssueTransactions)
                    .Include(i => i.ReverseJobInfos)
                    .Include(i => i.PayaTransactions)
                    .Include(i => i.SatnaTransactions)
                    .FirstOrDefaultAsync(f => f.TransactionId == model.TransactionId);

                if (transaction == null)
                    return await ApiResultFailed<EdghamTransactionStatusModel>.Create("تراکنش یافت نشد", 1108);

                if (transaction.IssueTransactions != null && transaction.IssueTransactions.Any())
                {
                    var issue = transaction.IssueTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse);
                    if (issue != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = issue.TransactionCode, TransactionDate = issue.InsertDate, TransactionStatus = TransactionStatus.Reversed.ToString() });

                    issue = transaction.IssueTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocument);
                    if (issue != null)
                    {
                        if (transaction.ReverseJobInfos.Count > 0)
                            return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = issue.TransactionCode, TransactionDate = issue.CreateDateTime, TransactionStatus = TransactionStatus.Reversing.ToString() });

                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = issue.TransactionCode, TransactionDate = issue.CreateDateTime, TransactionStatus = TransactionStatus.Success.ToString() });

                    }

                    issue = transaction.IssueTransactions.FirstOrDefault(a => !a.IsSuccess && a.TransactionType == TransactionKind.IssueDocument);
                    if (issue != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = issue.TransactionCode, TransactionDate = issue.CreateDateTime, TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }

                if (transaction.InstallmentPaymentTransactions != null && transaction.InstallmentPaymentTransactions.Any())
                {
                    var installment = transaction.InstallmentPaymentTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPaymentReverse);
                    if (installment != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = installment.TransactionCode, TransactionDate = installment.InsertDate, TransactionStatus = TransactionStatus.Reversed.ToString() });

                    installment = transaction.InstallmentPaymentTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPayment);
                    if (installment != null)
                    {
                        if (transaction.ReverseJobInfos.Count > 0)
                            return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = installment.TransactionCode, TransactionDate = installment.CreateDateTime, TransactionStatus = TransactionStatus.Reversing.ToString() });

                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = installment.TransactionCode, TransactionDate = installment.CreateDateTime, TransactionStatus = TransactionStatus.Success.ToString() });
                    }

                    installment = transaction.InstallmentPaymentTransactions.FirstOrDefault(a => !a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPayment);
                    if (installment != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = installment.TransactionCode, TransactionDate = installment.CreateDateTime, TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }

                if (transaction.ChequeWithrawTransactions != null && transaction.ChequeWithrawTransactions.Any())
                {
                    var chequeWithraw = transaction.ChequeWithrawTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithrawReverse);
                    if (chequeWithraw != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = chequeWithraw.TransactionCode, TransactionDate = chequeWithraw.InsertDate, TransactionStatus = TransactionStatus.Reversed.ToString() });

                    chequeWithraw = transaction.ChequeWithrawTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithraw);
                    if (chequeWithraw != null)
                    {
                        if (transaction.ReverseJobInfos.Count > 0)
                            return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = chequeWithraw.TransactionCode, TransactionDate = chequeWithraw.CreateDateTime, TransactionStatus = TransactionStatus.Reversing.ToString() });

                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = chequeWithraw.TransactionCode, TransactionDate = chequeWithraw.CreateDateTime, TransactionStatus = TransactionStatus.Success.ToString() });
                    }


                    chequeWithraw = transaction.ChequeWithrawTransactions.FirstOrDefault(a => !a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithraw);
                    if (chequeWithraw != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = chequeWithraw.TransactionCode, TransactionDate = chequeWithraw.CreateDateTime, TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }

                if (transaction.PayaTransactions != null && transaction.PayaTransactions.Any())
                {
                    var paya = transaction.PayaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.PayaReverse);
                    if (paya != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = paya.TransactionCode, TransactionDate = paya.InsertDate, TransactionStatus = TransactionStatus.Reversed.ToString() });

                    paya = transaction.PayaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.Paya);
                    if (paya != null)
                    {
                        if (transaction.ReverseJobInfos.Count > 0)
                            return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = paya.TransactionCode, TransactionDate = paya.CreateDateTime, TransactionStatus = TransactionStatus.Reversing.ToString() });

                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = paya.TransactionCode, TransactionDate = paya.CreateDateTime, TransactionStatus = TransactionStatus.Success.ToString() });
                    }


                    paya = transaction.PayaTransactions.FirstOrDefault(a => !a.IsSuccess && a.TransactionType == TransactionKind.Paya);
                    if (paya != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = paya.TransactionCode, TransactionDate = paya.CreateDateTime, TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }

                if (transaction.SatnaTransactions != null && transaction.SatnaTransactions.Any())
                {
                    var satna = transaction.SatnaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.SatnaReverse);
                    if (satna != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = satna.TransactionCode, TransactionDate = satna.InsertDate, TransactionStatus = TransactionStatus.Reversed.ToString() });

                    satna = transaction.SatnaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.Satna);
                    if (satna != null)
                    {
                        if (transaction.ReverseJobInfos.Count > 0)
                            return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = satna.TransactionCode, TransactionDate = satna.CreateDateTime, TransactionStatus = TransactionStatus.Reversing.ToString() });

                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = satna.TransactionCode, TransactionDate = satna.CreateDateTime, TransactionStatus = TransactionStatus.Success.ToString() });
                    }


                    satna = transaction.SatnaTransactions.FirstOrDefault(a => !a.IsSuccess && a.TransactionType == TransactionKind.Satna);
                    if (satna != null)
                        return await ApiResultSuccess<EdghamTransactionStatusModel>.Create(new EdghamTransactionStatusModel { TransactionCode = satna.TransactionCode, TransactionDate = satna.CreateDateTime, TransactionStatus = TransactionStatus.UnSuccess.ToString() });
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.TransactionId} -" + ex.Message);
                return await ApiResultFailed<EdghamTransactionStatusModel>.Create();
            }

            return await ApiResultFailed<EdghamTransactionStatusModel>.Create("تراکنش یافت نشد", 1108);
        }

        [Route("GeneralReverse")]
        [HttpPost]
        public async Task<ApiResult<IEnumerable<object>>> GeneralReverse(SearchTransactionModel model)
        {
            model.TransactionId = string.IsNullOrWhiteSpace(model.TransactionId) ? model.UID : model.TransactionId;

            logger.LogInformation($"RId- {model.TransactionId} - GeneralRev Trx.");

            try
            {
                var transaction = await Context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == model.TransactionId);

                if (transaction == null)
                    return await ApiResultFailed<IEnumerable<object>>.Create("تراکنش یافت نشد", 1108);

                if (transaction.Irreversible)
                    return await ApiResultFailed<IEnumerable<object>>.Create("تراکنش غیر قابل بازگشت می باشد", 1767);

                if (transaction.State == TransactionState.Verified)
                    return await ApiResultFailed<IEnumerable<object>>.Create("تراکنش تایید شده غیر قابل بازگشت می باشد", 1982);

                var isReverseByKindStep = !string.IsNullOrEmpty(transaction.TransactionKindStep);
                if (transaction.State == TransactionState.Reversed && isReverseByKindStep && !string.IsNullOrEmpty(transaction.ReversedObject))
                {
                    return await ApiResultSuccess<IEnumerable<object>>.Create(transaction.ReversedObject.JsonDeserialize<IEnumerable<object>>());
                }

                if (transaction.State != TransactionState.Success && transaction.State != TransactionState.Reversed)
                {
                    var (rsCode, faMessage) = GetResultMessageByTrxState(transaction.State);
                    return await ApiResultFailed<IEnumerable<object>>.Create(faMessage, rsCode);
                }

                List<object> tranReversedModels = null;
                List<string> tranKindReversed = null;
                List<ReverseCollectionItem> reverseCollection = null;
                string[] kindSteps = null;

                if (isReverseByKindStep)
                {
                    kindSteps = transaction.TransactionKindStep?.SplitString(",");

                    var dbReversedModels = transaction.ReversedObject?.JsonDeserialize<List<object>>() ?? new List<object>();
                    tranReversedModels = dbReversedModels.Any()
                        ? Enumerable.Range(0, kindSteps.Length).Select(i => i > dbReversedModels.Count - 1 ? (object)null : dbReversedModels[i]).ToList()
                        : Enumerable.Range(0, kindSteps.Length).Select(s => (object)null).ToList();

                    var dbReversedKind = transaction.TransactionKindReversed?.SplitString(",").ToList() ?? new List<string>();
                    tranKindReversed = dbReversedKind.Any()
                        ? Enumerable.Range(0, kindSteps.Length).Select(i => i > dbReversedKind.Count - 1 ? "NotModified" : dbReversedKind[i]).ToList()
                        : Enumerable.Range(0, kindSteps.Length).Select(s => "NotModified").ToList();

                    reverseCollection = _reverseManager.GetReverseCollection(transaction, true, tranReversedModels, tranKindReversed);
                }
                else
                    reverseCollection = _reverseManager.GetReverseCollection(transaction);

                if (!reverseCollection.Any())
                    return await ApiResultFailed<IEnumerable<object>>.Create("تراکنش یافت نشد", 1108);

                if (reverseCollection.All(a => a.IsReversed))
                    return await ApiResultSuccess<IEnumerable<object>>.Create(reverseCollection.Select(a => a.ReverseTransaction));

                var reversedCollection = reverseCollection
                    .Where(a => a.IsReversed)
                    .Select(a => a.ReverseTransaction)
                    .Cast<object>()
                    .ToList();

                reverseCollection = reverseCollection
                    .Where(a => !a.IsReversed)
                    .OrderByDescending(a => a.FlowIndex)
                    .ToList();

                var totalReverseResult = true;
                var isRequierdChangeTrx = true;
                var lastUnsuccessMsg = "";
                var lastUnsuccessRsCode = 1981;

                if (isReverseByKindStep)
                {
                    var isMultiReverse = kindSteps?.Length > 1;

                    foreach (var item in reverseCollection)
                    {
                        var doReverse = await item.ReverseManager.DoReverseVer02(item.RequestId, item.TransactionId, item.RequestTransactionId);
                        if (!doReverse.IsSuccess)
                        {
                            totalReverseResult = false;
                            lastUnsuccessMsg = doReverse.Message;
                            lastUnsuccessRsCode = doReverse.RsCode;
                        }
                        tranReversedModels[item.FlowIndex] = doReverse.ReverseResult;
                        tranKindReversed[item.FlowIndex] = doReverse.IsSuccess ? doReverse.TransactionKind.ToString() : $"Failed";
                        isRequierdChangeTrx = isMultiReverse || !doReverse.SkipUnSuccessTrx;

                        if (!totalReverseResult && !transaction.SkipFailedReverse)
                            break;

                        if (doReverse.IsSuccess)
                            reversedCollection.Add(doReverse.ReverseResult);
                    }

                    if (isRequierdChangeTrx)
                    {
                        transaction.ReversedObject = tranReversedModels.ToSafeJson();
                        transaction.TransactionKindReversed = string.Join(",", tranKindReversed)?.TrimEnd(',');
                    }
                }
                else
                {
                    foreach (var item in reverseCollection)
                    {
                        var (reverseObj, isSuccess) = await item.ReverseManager.DoReverseVer01(item.RequestId, item.TransactionId, item.RequestTransactionId);
                        if (!isSuccess)
                            totalReverseResult = false;

                        if (!totalReverseResult && !transaction.SkipFailedReverse)
                            break;

                        if (isSuccess)
                            reversedCollection.Add(_reverseManager.GetReverseData((BaseTransactionModel)reverseObj));
                    }
                }

                if (!totalReverseResult)
                {
                    if (!isReverseByKindStep)
                        return await ApiResultFailed<IEnumerable<object>>.Create("درخواست بازگشت تراکنش ناموفق بود", 1981);

                    await Context.SaveChangesAsync();
                    lastUnsuccessMsg = string.IsNullOrWhiteSpace(lastUnsuccessMsg) ? "درخواست بازگشت تراکنش ناموفق بود" : lastUnsuccessMsg;
                    return await ApiResultFailed<IEnumerable<object>>.Create(lastUnsuccessMsg, lastUnsuccessRsCode);
                }

                if (isRequierdChangeTrx)
                {
                    transaction.State = TransactionState.Reversed;
                    await Context.SaveChangesAsync();
                }
                else
                {
                    transaction.State = transaction.EsbResponseRsCode == 1 ? TransactionState.Success : TransactionState.Failed;
                    await Context.SaveChangesAsync();
                }

                return await ApiResultSuccess<IEnumerable<object>>.Create(reversedCollection);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.TransactionId} - {ex.Message}");
                return await ApiResultFailed<IEnumerable<object>>.Create();
            }
        }

        [Route("GetEdghamTransactionReport")]
        [HttpPost]
        public async Task<ApiResult<IEnumerable<EdghamTransactionPeriodModel>>> GetEdghamTransactionReport(SearchTransactionDateTimePeriodModel model)
        {
            var tracker = Guid.NewGuid().ToString().Replace("-", "");
            logger.LogInformation($"RId- {tracker} - Get Edgham Trx Rep.");

            try
            {
                if (model.FromDateTime > model.ToDateTime)
                    return await ApiResultFailed<IEnumerable<EdghamTransactionPeriodModel>>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);

                var transactionList = await Context.Transactions
                    .Include(i => i.ChequeWithrawTransactions)
                    .Include(i => i.InstallmentPaymentTransactions)
                    .Include(i => i.IssueTransactions)
                    .Where(w => (w.ClientId == model.ClientId && model.ClientId != 0) || model.ClientId == 0)
                    .Where(w => w.InsertDate >= model.FromDateTime)
                    .Where(w => w.InsertDate <= model.ToDateTime)
                    .Where(w => w.IssueTransactions.Any() || w.InstallmentPaymentTransactions.Any() || w.ChequeWithrawTransactions.Any())
                    .OrderBy(o => o.InsertDate)
                    .AsNoTracking()
                    .ToListAsync();

                if (transactionList != null && transactionList.Any())
                {
                    var result = EdghamTransactionPeriodModel.Set(transactionList);

                    //String.Join(Environment.NewLine, result.Select(x => x.ToString()).ToArray())
                    return await ApiResultSuccess<IEnumerable<EdghamTransactionPeriodModel>>.Create(result);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {tracker} -" + ex.Message);
                return await ApiResultFailed<IEnumerable<EdghamTransactionPeriodModel>>.Create();
            }

            return await ApiResultFailed<IEnumerable<EdghamTransactionPeriodModel>>.Create("تراکنش یافت نشد", 1108);
        }

        [Route("UpdateState")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdateState(UpdateTransactionStateModel model)
        {
            logger.LogInformation($"RId- {model.TransactionId} - update Trx State. {model.ToSafeJson()}");

            try
            {
                if (string.IsNullOrEmpty(model.TransactionId))
                    return await ApiResultFailed<bool>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);

                var trx = await Context.Transactions.FirstOrDefaultAsync(f => f.TransactionId == model.TransactionId);

                if (trx == null)
                    return await ApiResultFailed<bool>.Create("تراکنش یافت نشد", 1108);

                trx.State = model.State;
                trx.TransactionKindReversed = model.TransactionKindReversed;
                trx.ReversedObject = model.ReversedObject;

                await Context.SaveChangesAsync();

                return await ApiResultSuccess<bool>.Create(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.TransactionId} -" + ex.Message);
                return await ApiResultFailed<bool>.Create();
            }
        }

        #region PrivateMethods

        private async Task<bool> Insert(Transaction entityModel)
        {
            try
            {
                await Context.Transactions.AddAsync(entityModel);
                await Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ReCreateDbContext();
                return false;
            }
            return true;
        }

        private async Task<TransactionSmallViewModel> Update(TransactionSmallInsertOrUpdateModel model)
        {
            TransactionSmallViewModel resultModel;
            var defaultRsCode = 0;
            var isOriginalTrx = true;
            try
            {
                var transaction = await Context.Transactions.FirstOrDefaultAsync(f => f.TransactionId == model.TransactionId);
                if (transaction != null)
                {
                    if (transaction.ModuleApiId == model.ModuleApiId)
                    {
                        if (transaction.State == TransactionState.Reversed || transaction.State == TransactionState.Failed)
                        {
                            logger.LogInformation($"RId- {model.RequestId} -Before TrxId:{model.TransactionId} - State:{transaction.State} - Reused:{transaction.ReusedCount}.");
                            if (transaction.State == TransactionState.Reversed)
                            {
                                transaction.ReusedCount++;
                            }

                            transaction.State = TransactionState.InProgress;

                            if (await Context.SaveChangesAsync() > 0)
                            {
                                defaultRsCode = 1;
                                isOriginalTrx = false;
                                logger.LogInformation($"RId- {model.RequestId} -After TrxId:{model.TransactionId} - State:{transaction.State} - Reused:{transaction.ReusedCount}.");
                            }
                        }
                        resultModel = GetTransactionSmallModelFromTransaction(transaction, defaultRsCode, isOriginalTrx);
                    }
                    else
                    {
                        model.InsertDate = transaction.InsertDate;
                        resultModel = TransactionSmallViewModel.SetFailed(model, 1480);
                        logger.LogInformation($"RId- {model.RequestId} -TrxId:{model.TransactionId} - DBModuleApiId:{transaction.ModuleApiId} - ReqModuleApiId:{ model.ModuleApiId}");
                    }
                }
                else
                    throw new Exception("Trx not Found");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model.RequestId} - Req Get TrxId Update +{ex.Message}");
                throw;
            }
            return resultModel;
        }

        private async Task<bool> ThreePartTrxInsert(string trxId)
        {
            try
            {
                await Context.TransactionIds.AddAsync(new TransactionId { Id = trxId });
                await Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ReCreateDbContext();
                return false;
            }
            return true;
        }

        private (int RsCode, string faMessage) GetResultMessageByTrxState(TransactionState? tranState)
        {
            switch (tranState)
            {
                case TransactionState.InProgress: return (1975, "تراکنش قبلی در حال انجام است");
                case TransactionState.Success: return (1735, "تراکنش قبلا انجام شده و موفقيت آميز بوده است");
                case TransactionState.Failed: return (1979, "تراکنش قبلا انجام شده و نا موفق بوده است");
                case TransactionState.Reversing: return (1976, "تراکنش در حال بازگشت/اصلاحیه می باشد");
                case TransactionState.Reversed: return (1977, "تراکنش بازگشت/اصلاحیه با موفقیت انجام شده است");
                case TransactionState.Verified: return (1983, "تراکنش قبلا باموفقیت انجام و تایید شده است");
                case TransactionState.Unkown:
                case null:
                default: return (1978, "وضعیت تراکنش نا مشخص می باشد");
            }
        }

        private TransactionSmallViewModel GetTransactionSmallModelFromTransaction(Transaction transaction, int defaultRsCode = 0, bool? isOriginalTrx = true)
        {
            if (transaction == null)
                return null;

            var startDate = PersianDateTimeHelper.ParseShort(_options.Btm.UseTransactionStoryRsCodeFromDate).ToDateTime();
            var trxExtraPartStartIndex = transaction.ReusedCount > 0 ? (transaction.TransactionKindStep?.SplitString(",")?.Length ?? 1) * transaction.ReusedCount : 0;

            return new TransactionSmallViewModel
            {
                TransactionId = transaction.TransactionId,
                RequestId = transaction.RequestId,
                ClientId = transaction.ClientId,
                State = transaction.State,
                RsCode = defaultRsCode > 0 ? defaultRsCode : transaction.InsertDate >= startDate ? GetResultMessageByTrxState(transaction.State).RsCode : 1056,
                Body = transaction.ResponseBody,
                ReqBody = transaction.RequestBody,
                UpdatedDateTime = transaction.UpdatedDateTime,
                InsertDate = transaction.InsertDate,
                RequestDateTime = transaction.RequestDateTime,
                TransactionKindReversed = transaction.TransactionKindReversed,
                TransactionKindStep = transaction.TransactionKindStep,
                ReusedCount = transaction.ReusedCount,
                IsOriginalTransaction = isOriginalTrx,
                TrxExtraPartStartIndex = trxExtraPartStartIndex
            };
        }


        #endregion
    }
}