using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Services
{
    public class NotificationService : IHostedService, IDisposable
    {
        private int _executionCount;
        private readonly ILogger<NotificationService> _logger;
        private Timer _timer;
        private readonly Options _options;
        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private readonly INotifManager _notifManager;

        public NotificationService(ILogger<NotificationService> logger, IOptions<Options> options, INotifManager notifManager)
        {
            _logger = logger;
            _options = options.Value;
            _notifManager = notifManager;
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Notify Service running.");
            try
            {
                var now = DateTime.Now;
                var startTime = _options.Job.Notification.StartTime;
                if (TimeSpan.FromMilliseconds(_options.Job.Notification.Interval).TotalDays >= 1)
                {
                    var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                    startTime = now <= today ? today : today.AddDays(1);
                }
                else
                {
                    var dayIntervalMinutes = TimeSpan.FromMilliseconds(_options.Job.Notification.Interval).TotalMinutes;
                    if (now > startTime)
                        do startTime = startTime.AddMinutes(dayIntervalMinutes);
                        while (startTime < now);
                    else
                    {
                        var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                        while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes)
                            startTime = startTime.Subtract(timeSpan);
                    }
                }

                var dueTime = (startTime - DateTime.Now);
                _timer = new Timer(DoWork, null, dueTime, TimeSpan.FromMilliseconds(_options.Job.Notification.Interval));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Notify Service running.");
                throw;
            }

            return Task.CompletedTask;
        }

        private async void DoWork(object state)
        {
            try
            {
                _logger.LogInformation("Try to exec Notify service.");
                if (!_runningFlag)
                {
                    RunningSemaphore.WaitOne();

                    if (_runningFlag)
                    {
                        _logger.LogWarning("Another Job is Running !?", "NotifySrv Job is in running state.");
                        return;
                    }

                    _runningFlag = true;
                    RunningSemaphore.Release();
                }
                else
                {
                    _logger.LogWarning("Another Job is Running !!!??", "NotifySrv Job is in running state.");
                    return;
                }
                _logger.LogInformation($"NotifySrv  is working. Total run: {Interlocked.Increment(ref _executionCount)}.");


                if (_options.Job.Notification.Enabled)
                    await DoAction();
                else
                    _logger.LogInformation("NotifySrv is disabled");

                _logger.LogInformation("NotifySrv is finished");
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
            _logger.LogInformation("NotifySrv is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        private async Task DoAction()
        {
            _logger.LogInformation("NotifySrv DoAct func started");
            var dateTimeNow = DateTime.Now;
            string reqId = string.Empty;
            try
            {
                using (var dc = new TransactionsContext())
                {
                    var notifJobs = dc.Notifications
                        .Where(a => a.RetryCount < _options.Job.Notification.MaxTryCount)
                        .Where(a => a.ActivationDateTime == null || a.ActivationDateTime <= dateTimeNow)
                        .OrderBy(o=>o.RetryCount)
                        .Take(_options.Job.Notification.MaxNotifPerRunningJob)
                        .ToList();

                    _logger.LogInformation($"notif count :{notifJobs.Count}");

                    foreach (var notifJobInfo in notifJobs)
                    {
                        reqId = notifJobInfo.RequestId;
                        _logger.LogInformation($"RId- {reqId} - Try to notify - content:{notifJobInfo.ToJson()}");

                        var notifResult = true;
                        switch (notifJobInfo.NotifKind)
                        {
                            case NotificationKind.Paya:
                                {
                                    notifResult = await PayaNotif(notifJobInfo);
                                    break;
                                }
                            case NotificationKind.satna:
                                {
                                    notifResult = await SatnaNotif(notifJobInfo);
                                    break;
                                }
                            case NotificationKind.IranNaraChequebookInfoFile:
                                {
                                    notifResult = await IranNaraChequebookInfoFile(notifJobInfo);
                                    break;
                                }
                            case NotificationKind.TashilatInstallmentPaymentCard:
                                {
                                    notifResult = await TashilatInstallmentPaymentCard(notifJobInfo);
                                    break;
                                }
                            case NotificationKind.HubTransferVerifyAcquirer:
                                {
                                    notifResult = await HubTransferAcquirerNotif(notifJobInfo);
                                    break;
                                }
                            case NotificationKind.AsyncRequest:
                            {
                                notifResult = await AsyncReqNotif(notifJobInfo);

                                break;
                            }
                        }
                        if (notifResult)
                            dc.Notifications.Remove(notifJobInfo);
                        else
                            notifJobInfo.RetryCount++;
                    }
                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {reqId} - {ex.Message}");
            }
            _logger.LogInformation("NotifySrv DoAct finished.");
        }

        private async Task<bool> PayaNotif(Notification notif)
        {
            var revResult = false;
            try
            {
                _logger.LogInformation($"RId-{notif.RequestId} - Try to PayaNotif");
                using (var dc = new TransactionsContext())
                {
                    var payaTransaction =  dc.PayaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess);
                    var endToEndId = payaTransaction?.EndToEndId;
                    var branch = payaTransaction?.Branch;
                    if (!string.IsNullOrWhiteSpace(endToEndId))
                    {
                        _logger.LogInformation($"RId-{notif.RequestId} - PayaNotif EndToEndId: {endToEndId}");

                        var callResponse =
                            await _notifManager.DoPayaSendNotif(notif.RequestId, endToEndId, notif.RequestZone, branch);
                        revResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

                        if (revResult)
                        {
                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                            if (tran != null)
                                tran.State = TransactionState.Verified;
                            else
                                _logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
                        }

                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogWarning($"RId-{notif.RequestId} - EndToEndId is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }

            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
            return revResult;
        }

        private async Task<bool> SatnaNotif(Notification notif)
        {
            var notifResult = false;
            try
            {
                _logger.LogInformation($"RId-{notif.RequestId} - Try to SatnaNotif.");
                using (var dc = new TransactionsContext())
                {
                    var satnaTransaction = dc.SatnaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess);
                    var userRefNum = satnaTransaction?.UserReferenceNumber;
                    var branch = satnaTransaction.Branch;


                    _logger.LogInformation($"RId-{notif.Id} - SatnaNotif UserRefNum: {userRefNum}");

                    if (!string.IsNullOrWhiteSpace(userRefNum))
                    {
                        var callResponse = await _notifManager.DoSatnaSendNotif(notif.RequestId, userRefNum, notif.RequestZone, branch);
                        notifResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

                        if (notifResult)
                        {
                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                            if (tran != null)
                                tran.State = TransactionState.Verified;
                            else
                                _logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
                        }

                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogWarning($"RId-{notif.RequestId} - UserRefNum is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            _logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");
            return notifResult;
        }

        private async Task<bool> IranNaraChequebookInfoFile(Notification notif)
        {
            var revResult = false;
            try
            {
                _logger.LogInformation($"RId-{notif.RequestId} - Try to IranNaraChequebookInfoFile object: {notif.ToJson()}");
                using (var dc = new TransactionsContext())
                {
                    var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var callResponse = await _notifManager.DoChequebookInfoFile(notif.RequestId, body, notif.RequestZone);
                        revResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
            return revResult;
        }

        private async Task<bool> TashilatInstallmentPaymentCard(Notification notif)
        {
            var revResult = false;
            try
            {
                _logger.LogInformation($"RId-{notif.RequestId}- Try to TashilatInstallmentPaymentCard Notif Id: {notif.Id}");
                using (var dc = new TransactionsContext())
                {
                    if (!string.IsNullOrWhiteSpace(notif.Body))
                    {
                        var callResponse = await _notifManager.DoTashilatInstallmentPaymentCard(notif.RequestId, notif.Body, notif.RequestZone);
                        revResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
            return revResult;
        }

        private async Task<bool> HubTransferAcquirerNotif(Notification notif)
        {
            var revResult = false;
            try
            {
                _logger.LogInformation($"RId-{notif.RequestId} - Try to HubTranVerifyAcq");
                using (var dc = new TransactionsContext())
                {
                    if (!string.IsNullOrWhiteSpace(notif.Body))
                    {
                        var callResponse = await _notifManager.DoHubTransferVerifyAcquirer(notif.RequestId, notif.Body, notif.RequestZone);
                        revResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

                        if (revResult)
                        {
                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                            if (tran != null)
                                tran.State = TransactionState.Verified;
                            else
                                _logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
                        }

                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
            return revResult;
        }

        private async Task<bool> AsyncReqNotif(Notification notif)
        {
            var notifResult = false;
            try
            {
                _logger.LogInformation($"RId-{notif.RequestId} - Try to AsyncReqNotif");
                using (var dc = new TransactionsContext())
                {
                    if (!string.IsNullOrWhiteSpace(notif.Body))
                    {
                        var (result, response) = await _notifManager.DoAsyncReqNotif(notif.RequestId, notif.Body, notif.RequestZone);
                        notifResult = result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, response));

                        await dc.SaveChangesAsync();
                    }
                    else
                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            _logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");
            return notifResult;
        }

        private NotificationStory GetNotifStoryDbModel(Notification notif, string callResponse)
        {
            if (notif == null)
                return null;
            return new NotificationStory
            {
                TransactionId = notif.Id,
                NotifKind = notif.NotifKind,
                RequestBody = notif.Body,
                ResponseBody = callResponse,
                RetryCount = notif.RetryCount,
                RequestZone = notif.RequestZone,
                RequestId = notif.RequestId,
                ActivationDateTime = notif.ActivationDateTime,
                BaseDateTime = notif.BaseDateTime,
                CreateDateTime = notif.CreateDateTime
            };
        }

    }
}
