using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ExtensionMethods = ServiceBus.ApiGateway.Core.Business.Mediator.ExtensionMethods;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ReverseJobInfo = ServiceBus.ApiGateway.BTM.Models.ReverseJobInfo;

namespace ServiceBus.ApiGateway.BTM.Services
{
    public class ReverseJobInfoService : IHostedService, IDisposable
    {
        private int _executionCount;
        private readonly ILogger<ReverseJobInfoService> _logger;
        private Timer _timer;
        private readonly Options _options;
        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private readonly IRequestManager _requestManager;
        private readonly IGeneralReverseManager _reverseManager;

        public ReverseJobInfoService(ILogger<ReverseJobInfoService> logger, IOptions<Options> options, IRequestManager requestManager, IGeneralReverseManager reverseManager)
        {
            _logger = logger;
            _options = options.Value;
            _requestManager = requestManager;
            _reverseManager = reverseManager;
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("RevJobInfoSrv running.");
            try
            {
                var now = DateTime.Now;
                var startTime = _options.Job.ReverseJobInfo.StartTime;
                if (TimeSpan.FromMilliseconds(_options.Job.ReverseJobInfo.Interval).TotalDays >= 1)
                {
                    var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                    startTime = now <= today ? today : today.AddDays(1);
                }
                else
                {
                    var dayIntervalMinutes = TimeSpan.FromMilliseconds(_options.Job.ReverseJobInfo.Interval).TotalMinutes;
                    if (now > startTime)
                        do startTime = startTime.AddMinutes(dayIntervalMinutes);
                        while (startTime < now);
                    else
                    {
                        var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                        while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes) startTime = startTime.Subtract(timeSpan);
                    }
                }

                var dueTime = startTime - DateTime.Now;

                _timer = new Timer(DoWork, null, dueTime, TimeSpan.FromMilliseconds(_options.Job.ReverseJobInfo.Interval));
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "RevJobInfoSrv.");
                throw;
            }

            return Task.CompletedTask;
        }

        private async void DoWork(object state)
        {
            try
            {
                _logger.LogInformation("Try to exec RevJobInfoSrv.");
                if (!_runningFlag)
                {
                    RunningSemaphore.WaitOne();

                    if (_runningFlag)
                    {
                        _logger.LogWarning("Another Job is Running !!!??", "RevJobInfo Job is in running state.");
                        return;
                    }

                    _runningFlag = true;
                    RunningSemaphore.Release();
                }
                else
                {
                    _logger.LogWarning("Another Job is Running !!!??", "RevJobInfo Job is in running state.");
                    return;
                }

                _logger.LogInformation($"RevJobInfoSrv is working. Total run: {Interlocked.Increment(ref _executionCount)}.");

                if (_options.Job.ReverseJobInfo.Enabled)
                    await DoAction();
                else
                    _logger.LogInformation("RevJobInfoSrv is disabled.");

                _logger.LogInformation("RevJobInfoSrv is finished");
                RunningSemaphore.WaitOne();
                _runningFlag = false;
                RunningSemaphore.Release();
            }
            catch (Exception ex)
            {
                RunningSemaphore.WaitOne();
                _runningFlag = false;
                RunningSemaphore.Release();
                _logger.LogError(ex, ex.Message);
            }
        }

        public Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("RevJobInfoSrv is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        private async Task DoAction()
        {
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            _logger.LogInformation($"id-{guid} RevJobInfo DoAct func started.");
            string tid = string.Empty;
            string reqId = string.Empty;
            bool skipFailedReverse;
            var collection = new List<ReverseCollectionItem>();
            bool isReverseByKindStep;
            List<object> tranReversedModels = null;
            List<string> tranKindReversed = null;
            string[] kindSteps;
            try
            {
                using (var dc = new TransactionsContext())
                {
                    var transactionReverses = dc.ReverseJobInfos
                        .Include(i => i.Transaction)
                        .Where(w => w.RetryCount < _options.Job.ReverseJobInfo.MaxTryCount)
                        .Take(_options.Job.ReverseJobInfo.MaxReversePerRunningJob).ToList();

                    _logger.LogInformation($"id-{guid} - RevJobInfos Count:{transactionReverses.AsEnumerable().Count()}");
                    foreach (var reverseObj in transactionReverses)
                    {
                        collection.Clear();
                        kindSteps = null;
                        tid = reverseObj.TransactionId;
                        if (reverseObj.Transaction == null)
                        {
                            _logger.LogWarning($@"ReverseObj Trx not found TrxId:{tid}");
                            reverseObj.RetryCount++;
                            if (reverseObj.RetryCount > _options.Job.ReverseJobInfo.MaxTryCount / 10)
                            {
                                dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, FailedReverseStatus.TrxNotFound));
                                dc.ReverseJobInfos.Remove(reverseObj);
                            }
                            continue;
                        }
                        reqId = reverseObj.Transaction.RequestId;
                        _logger.LogInformation($"Req- {reqId} - Try to Rev TrxId: {tid} tryCount: {reverseObj.RetryCount}");

                        if (reverseObj.Transaction.Irreversible || reverseObj.Transaction.State == TransactionState.Verified)
                        {
                            _logger.LogInformation($@"Req- {reqId} - Orig Trx Irreversible/Verified TrxId:{tid}");
                            dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, reverseObj.Transaction.Irreversible ? FailedReverseStatus.IrreversibleTrx : FailedReverseStatus.VerifiedTrx));
                            dc.ReverseJobInfos.Remove(reverseObj);
                            continue;
                        }

                        skipFailedReverse = reverseObj.Transaction.SkipFailedReverse;
                        isReverseByKindStep = !string.IsNullOrEmpty(reverseObj.Transaction.TransactionKindStep);

                        if (isReverseByKindStep)
                        {
                            _logger.LogInformation($"Req- {reqId} - Rev TrxId: {tid} - KindStep:{reverseObj.Transaction.TransactionKindStep} - ReversedKind:{reverseObj.Transaction.TransactionKindReversed}.");

                            kindSteps = reverseObj.Transaction.TransactionKindStep?.SplitString(",");

                            var dbReversedModels = reverseObj.Transaction.ReversedObject?.JsonDeserialize<List<object>>() ?? new List<object>();
                            tranReversedModels = dbReversedModels.Any() 
                                ? Enumerable.Range(0, kindSteps.Length).Select(i => i > dbReversedModels.Count-1 ? (object)null : dbReversedModels[i]).ToList() 
                                : Enumerable.Range(0, kindSteps.Length).Select(s=> (object) null).ToList();

                            var dbReversedKind = reverseObj.Transaction.TransactionKindReversed ?.SplitString(",").ToList() ?? new List<string>();
                            tranKindReversed = dbReversedKind.Any() 
                                ? Enumerable.Range(0, kindSteps.Length).Select(i => i > dbReversedKind.Count-1 ? "NotModified" : dbReversedKind[i]).ToList() 
                                : Enumerable.Range(0, kindSteps.Length).Select(s => "NotModified").ToList();

                            collection = _reverseManager.GetReverseCollection(reverseObj.Transaction, false, tranReversedModels, tranKindReversed)
                                 .Where(a => !a.IsReversed)
                                 .OrderByDescending(a => a.FlowIndex)
                                 .ToList();
                        }
                        else
                        {
                            _logger.LogInformation($"Req- {reqId} - Rev OldVer TrxId: {tid}");
                            collection = _reverseManager.GetReverseCollection(reverseObj.Transaction)
                                 .Where(a => !a.IsReversed)
                                 .OrderByDescending(a => a.FlowIndex)
                                 .ToList();
                        }

                        if (!collection.Any())
                        {
                            _logger.LogWarning($"Req- {reqId} - Trx not found for rev TrxId: {tid}");
                            if (reverseObj.RetryCount > _options.Job.ReverseJobInfo.MaxTryCount / 10)
                            {
                                dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, FailedReverseStatus.SubTrxNotFound));
                                dc.ReverseJobInfos.Remove(reverseObj);
                            }
                            else
                                reverseObj.RetryCount++;
                            continue;
                        }

                        var reverseResult = true;
                        var isRequierdChangeTrx = true;

                        if (isReverseByKindStep)
                        {
                            var isMultiReverse = kindSteps?.Length > 1;

                            foreach (var item in collection)
                            {
                                var doReverse = (await item.ReverseManager.DoReverseVer02(item.RequestId, item.TransactionId, item.RequestTransactionId));
                                if (!doReverse.IsSuccess)
                                    reverseResult = false;

                                tranReversedModels[item.FlowIndex] = doReverse.ReverseResult;
                                tranKindReversed[item.FlowIndex] = doReverse.IsSuccess ? doReverse.TransactionKind.ToString() : $"Failed-try{reverseObj.RetryCount + 1}";

                                isRequierdChangeTrx = isMultiReverse || !doReverse.SkipUnSuccessTrx;

                                if (!reverseResult && !skipFailedReverse)
                                    break;
                            }

                            if (isRequierdChangeTrx)
                            {
                                reverseObj.Transaction.ReversedObject = tranReversedModels.ToSafeJson();
                                reverseObj.Transaction.TransactionKindReversed = string.Join(",", tranKindReversed)?.TrimEnd(',');
                            }
                        }
                        else
                            foreach (var item in collection)
                            {
                                if (!(await item.ReverseManager.DoReverseVer01(item.RequestId, item.TransactionId, item.RequestTransactionId)).IsSuccess)
                                    reverseResult = false;

                                if (!reverseResult && !skipFailedReverse)
                                    break;
                            }

                        if (reverseResult)
                        {
                            if (isRequierdChangeTrx)
                                reverseObj.Transaction.State = TransactionState.Reversed;
                            else
                            {
                                reverseObj.Transaction.State = reverseObj.Transaction.EsbResponseRsCode == 1 ? TransactionState.Success : TransactionState.Failed;
                                await dc.SaveChangesAsync();
                            }

                            dc.ReverseJobInfos.Remove(reverseObj);
                        }
                        else
                        {
                            reverseObj.RetryCount++;
                            if (reverseObj.RetryCount >= _options.Job.ReverseJobInfo.MaxTryCount)
                            {
                                dc.FailedReverseJobInfos.Add(FailedReverseJobInfo.Set(reverseObj, FailedReverseStatus.MaxTry));
                                dc.ReverseJobInfos.Remove(reverseObj);
                            }
                        }
                    }

                    if (transactionReverses.Any())
                    {
                        await dc.SaveChangesAsync();
                        _logger.LogInformation($"id-{guid} -UpdateDb RevJobInfos");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"id-{guid} - Req- {reqId} - TrxId:{tid}" + ex.Message);
            }

            _logger.LogInformation($"id-{guid} - RevJobInfoSrv DoAction finished.");
        }
    }
}
