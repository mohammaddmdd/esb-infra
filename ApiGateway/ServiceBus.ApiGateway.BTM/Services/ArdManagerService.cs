using System;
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
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using StackExchange.Redis.Extensions.Core.Abstractions;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Services
{
    public class ArdManagerService : IHostedService, IDisposable
    {
        private int _executionCount;
        private readonly ILogger<ArdManagerService> _logger;
        private Timer _timer;
        private readonly Options _options;
        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private readonly IReverseHandler _reverseHandler;
        //private readonly IRedisCacheClient _redis;
        private readonly IProcessReverseResponse _processServiceCall;

        public ArdManagerService(ILogger<ArdManagerService> logger, IOptions<Options> options, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _logger = logger;
            _options = options.Value;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
           // _redis = redis;
        }

        public Task StartAsync(CancellationToken stoppingToken)

        {
            _logger.LogInformation("ArdMgrSrv running.");
            try
            {
                var now = DateTime.Now;
                var startTime = _options.Job.Ard.StartTime;
                if (TimeSpan.FromMilliseconds(_options.Job.Ard.Interval).TotalDays >= 1)
                {
                    var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                    startTime = now <= today ? today : today.AddDays(1);
                }
                else
                {
                    var dayIntervalMinutes = TimeSpan.FromMilliseconds(_options.Job.Ard.Interval).TotalMinutes;
                    if (now > startTime)
                        do startTime = startTime.AddMinutes(dayIntervalMinutes);
                        while (startTime < now);
                    else
                    {
                        var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                        while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes) startTime = startTime.Subtract(timeSpan);
                    }
                }

                var dueTime = (startTime - DateTime.Now);

                _timer = new Timer(DoWork, null, dueTime, TimeSpan.FromMilliseconds(_options.Job.Ard.Interval));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ArdMgrSrv running.");
                throw;
            }

            return Task.CompletedTask;
        }

        private async void DoWork(object state)
        {
            try
            {
                _logger.LogInformation("Try to exec ArdMgrSrv.");
                if (!_runningFlag)
                {
                    RunningSemaphore.WaitOne();

                    if (_runningFlag)
                    {
                        _logger.LogWarning("Another Job is Running !!!??", "ArdMgr Job is in running state.");
                        return;
                    }

                    _runningFlag = true;
                    RunningSemaphore.Release();
                }
                else
                {
                    _logger.LogWarning("Another Job is Running !!!??", "ArdMgr Job is in running state.");
                    return;
                }
                _logger.LogInformation($"ArdMgrSrv is working. Total run: {Interlocked.Increment(ref _executionCount)}.");

                if (_options.Job.Ard.Enabled)
                    await DoAction();
                else
                    _logger.LogInformation("ArdMgrSrv is disabled");

                _logger.LogInformation("ArdMgrSrv is finished");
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
            _logger.LogInformation("ArdMgrSrv is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        private async Task DoAction()
        {
            _logger.LogInformation("ArdManager DoAct func started.");
            try
            {
                using (var dc = new TransactionsContext())
                {
                    var pendingPayments = await dc.ArdPaymentInvoices.Where(a =>
                       a.TransferState == (int)ArdInvoiceTransferState.VerifyPending &&
                       a.ExpirationTime.AddHours(_options.Job.Ard.MaximumCareTime) > DateTime.Now &&
                       a.ExpirationTime < DateTime.Now).ToListAsync();

                    _logger.LogInformation($"ArdVerifyPending RevCount:{pendingPayments.Count}.");

                    bool transRevResult;
                    foreach (var pendingPayment in pendingPayments)
                    {
                        var ardTrans = dc.ArdTransactions
                            .Include(i=>i.Transaction)
                            .Where(a => a.TokenId == pendingPayment.TokenId && !string.IsNullOrEmpty(a.RequestId) && a.State == ArdInvoiceTransferState.VerifyPending)
                            .OrderByDescending(a => a.InsertDate);

                        if (!ardTrans.Any())
                            continue;

                        transRevResult = false;
                        
                        foreach (var ardTran in ardTrans)
                        {
                            var doReverse = await new ArdReverseManager(_options, _logger, _reverseHandler, _processServiceCall).DoReverseVer02(ardTran.RequestId,ardTran.TransactionId, ardTran.TransactionId);

                            if(!doReverse.IsSuccess)
                            {
                                transRevResult = false;
                                break;
                            }

                            ardTran.Transaction.State = TransactionState.Reversed;
                            ardTran.Transaction.TransactionKindReversed = TransactionKind.ArdPayment.ToString();
                            ardTran.Transaction.ReversedObject = doReverse.ReverseResult.ToSafeJson();
                            pendingPayment.SecondDocNumber = ((ArdReverseResult) doReverse.ReverseResult).SecondDocNumber;
                            transRevResult = true;
                        }

                        if (transRevResult)
                        {
                            pendingPayment.TransferState = (int)ArdInvoiceTransferState.ReverseSucceeded;
                            await dc.SaveChangesAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            _logger.LogInformation("ArdMgr DoAct finished.");
        }

        //private async Task<bool> RemoveTransactionFromCache(Transaction transaction)
        //{
        //    try
        //    {
        //        var result = await _redis.Db0.RemoveAsync($"ArdToken:{transaction.ClientId}:{transaction.TransactionId.ToLowerInvariant()}");
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, ex.Message);
        //        return false;
        //    }
        //}
    }
}
