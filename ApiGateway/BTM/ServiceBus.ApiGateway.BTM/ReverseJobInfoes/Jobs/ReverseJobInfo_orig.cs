//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.BTM.Business;
//using ServiceBus.ApiGateway.BTM.Data;
//using ServiceBus.ApiGateway.BTM.DomainModels;
//using ServiceBus.ApiGateway.BTM.Helpers;
//using ServiceBus.ApiGateway.BTM.Models;
//using ServiceBus.ApiGateway.BTM.Services.ServiceManagerBases.LogicProcessors;
//using ServiceBus.ApiGateway.Core.Business.Enums;

//namespace ServiceBus.ApiGateway.BTM.Services.ReverseJobInfoServices
//{
//    public class ReverseJobInfoLogicProcessor1 : IServiceLogicProcessor<ReverseJobInfoServiceOptions>
//    {
//        private ReverseJobInfoServiceOptions _options;
//        private readonly ILogger _logger;
//        private readonly IGeneralReverseManager _generalReverseManager;
//        private TransactionsContext dc;

//        public ReverseJobInfoLogicProcessor1(ILogger logger, IGeneralReverseManager generalReverseManager,
//            TransactionsContext dbContext)
//        {
//            _logger = logger;
//            _generalReverseManager = generalReverseManager;
//            dc = dbContext;
//        }

//        public async Task Process(object state)
//        {
//            var guid = Guid.NewGuid().ToString().Replace("-", "");
//            var tid = string.Empty;
//            var reqId = string.Empty;
//            bool skipFailedReverse;
//            var collection = new List<ReverseCollectionItem>();
//            bool isReverseByKindStep;
//            List<object> tranReversedModels = null;
//            List<string> tranKindReversed = null;
//            string[] kindSteps;
//            _logger.LogInformation($"id-{guid} RevJobInfo DoAct func started.");
//            try
//            {
//                var transactionReverses = dc.ReverseJobInfos
//                        .Include(i => i.Transaction)
//                        .Where(w => w.RetryCount < _options.MaxTryCount)
//                        .Take(_options.MaxReversePerRunningJob).ToList();

//                    _logger.LogInformation($"id-{guid} - RevJobInfos Count:{transactionReverses.AsEnumerable().Count()}");
//                    foreach (var reverseObj in transactionReverses)
//                    {
//                        collection.Clear();
//                        kindSteps = null;
//                        tid = reverseObj.TransactionId;
//                        if (reverseObj.Transaction == null)
//                        {
//                            _logger.LogWarning($@"ReverseObj Trx not found TrxId:{tid}");
//                            reverseObj.RetryCount++;
//                            if (reverseObj.RetryCount > _options.MaxTryCount / 10)
//                            {
//                                dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, FailedReverseStatus.TrxNotFound));
//                                dc.ReverseJobInfos.Remove(reverseObj);
//                            }
//                            continue;
//                        }
//                        reqId = reverseObj.Transaction.RequestId;
//                        _logger.LogInformation($"Req- {reqId} - Try to Rev TrxId: {tid} tryCount: {reverseObj.RetryCount}");

//                        if (reverseObj.Transaction.Irreversible || reverseObj.Transaction.State == TransactionState.Verified)
//                        {
//                            _logger.LogInformation($@"Req- {reqId} - Orig Trx Irreversible/Verified TrxId:{tid}");
//                            dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, reverseObj.Transaction.Irreversible ? FailedReverseStatus.IrreversibleTrx : FailedReverseStatus.VerifiedTrx));
//                            dc.ReverseJobInfos.Remove(reverseObj);
//                            continue;
//                        }

//                        skipFailedReverse = reverseObj.Transaction.SkipFailedReverse;
//                        isReverseByKindStep = !string.IsNullOrEmpty(reverseObj.Transaction.TransactionKindStep);

//                        if (isReverseByKindStep)
//                        {
//                            _logger.LogInformation($"Req- {reqId} - Rev TrxId: {tid} - KindStep:{reverseObj.Transaction.TransactionKindStep} - ReversedKind:{reverseObj.Transaction.TransactionKindReversed}.");

//                            kindSteps = reverseObj.Transaction.TransactionKindStep?.SplitString(",");

//                            var dbReversedModels = reverseObj.Transaction.ReversedObject?.JsonDeserialize<List<object>>() ?? new List<object>();
//                            tranReversedModels = dbReversedModels.Any()
//                                ? Enumerable.Range(0, kindSteps.Length).Select(i => i > dbReversedModels.Count - 1 ? (object)null : dbReversedModels[i]).ToList()
//                                : Enumerable.Range(0, kindSteps.Length).Select(s => (object)null).ToList();

//                            var dbReversedKind = reverseObj.Transaction.TransactionKindReversed?.SplitString(",").ToList() ?? new List<string>();
//                            tranKindReversed = dbReversedKind.Any()
//                                ? Enumerable.Range(0, kindSteps.Length).Select(i => i > dbReversedKind.Count - 1 ? "NotModified" : dbReversedKind[i]).ToList()
//                                : Enumerable.Range(0, kindSteps.Length).Select(s => "NotModified").ToList();

//                            collection = _generalReverseManager.GetReverseCollection(reverseObj.Transaction, false, tranReversedModels, tranKindReversed)
//                                .Where(a => !a.IsReversed)
//                                .OrderByDescending(a => a.FlowIndex)
//                                .ToList();
//                        }
//                        else
//                        {
//                            _logger.LogInformation($"Req- {reqId} - Rev OldVer TrxId: {tid}");
//                            collection = _generalReverseManager.GetReverseCollection(reverseObj.Transaction)
//                                .Where(a => !a.IsReversed)
//                                .OrderByDescending(a => a.FlowIndex)
//                                .ToList();
//                        }

//                        if (!collection.Any())
//                        {
//                            _logger.LogWarning($"Req- {reqId} - Trx not found for rev TrxId: {tid}");
//                            if (reverseObj.RetryCount > _options.MaxTryCount / 10)
//                            {
//                                dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, FailedReverseStatus.SubTrxNotFound));
//                                dc.ReverseJobInfos.Remove(reverseObj);
//                            }
//                            else
//                                reverseObj.RetryCount++;
//                            continue;
//                        }

//                        var reverseResult = true;
//                        var isRequierdChangeTrx = true;

//                        if (isReverseByKindStep)
//                        {
//                            var isMultiReverse = kindSteps?.Length > 1;

//                            foreach (var item in collection)
//                            {
//                                var doReverse = (await item.ReverseManager.DoReverseVer02(item.RequestId, item.TransactionId, item.RequestTransactionId));
//                                if (!doReverse.IsSuccess)
//                                    reverseResult = false;

//                                tranReversedModels[item.FlowIndex] = doReverse.ReverseResult;
//                                tranKindReversed[item.FlowIndex] = doReverse.IsSuccess ? doReverse.TransactionKind.ToString() : $"Failed-try{reverseObj.RetryCount + 1}";

//                                isRequierdChangeTrx = isMultiReverse || !doReverse.SkipUnSuccessTrx;

//                                if (!reverseResult && !skipFailedReverse)
//                                    break;
//                            }

//                            if (isRequierdChangeTrx)
//                            {
//                                reverseObj.Transaction.ReversedObject = tranReversedModels.ToSafeJson();
//                                reverseObj.Transaction.TransactionKindReversed = string.Join(",", tranKindReversed)?.TrimEnd(',');
//                            }
//                        }
//                        else
//                            foreach (var item in collection)
//                            {
//                                if (!(await item.ReverseManager.DoReverseVer01(item.RequestId, item.TransactionId, item.RequestTransactionId)).IsSuccess)
//                                    reverseResult = false;

//                                if (!reverseResult && !skipFailedReverse)
//                                    break;
//                            }

//                        if (reverseResult)
//                        {
//                            if (isRequierdChangeTrx)
//                                reverseObj.Transaction.State = TransactionState.Reversed;
//                            else
//                            {
//                                reverseObj.Transaction.State = reverseObj.Transaction.EsbResponseRsCode == 1 ? TransactionState.Success : TransactionState.Failed;
//                                await dc.SaveChangesAsync();
//                            }

//                            dc.ReverseJobInfos.Remove(reverseObj);
//                        }
//                        else
//                        {
//                            reverseObj.RetryCount++;
//                            if (reverseObj.RetryCount >= _options.MaxTryCount)
//                            {
//                                dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, FailedReverseStatus.MaxTry));
//                                dc.ReverseJobInfos.Remove(reverseObj);
//                            }
//                        }
//                    }

//                    if (transactionReverses.Any())
//                    {
//                        await dc.SaveChangesAsync();
//                        _logger.LogInformation($"id-{guid} -UpdateDb RevJobInfos");
//                    }
               
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"id-{guid} - Req- {reqId} - TrxId:{tid} {ex.Message}");
//            }
//            finally
//            {
//                DisposeDbContext();
//            }
//            _logger.LogInformation($"id-{guid} - RevJobInfoSrv DoAction finished.");

//        }

//        protected virtual void DisposeDbContext()
//        {
//            dc?.Dispose();
//        }

//        public void SetOptionData(ReverseJobInfoServiceOptions options)
//        {
//            if (options == null)
//                throw new NotSupportedException();

//            _options = options;
//        }

//        public ReverseJobInfoServiceOptions GetOptions()
//        {
//            return _options;
//        }
//    }
//}