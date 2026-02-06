using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace TransactionService.Jobs
{
    public class ReverseJobManagement : BackgroundService
    {
        private readonly ILogger<ReverseJobManagement> _logger;
        private static ILogger<ReverseJobManagement> _staticlogger;
        private readonly IOptions<QueueConfiguration> _options;
        private readonly IRedisCacheClient _redis;

        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private readonly Timer _timer = new Timer(DoWork, null, Timeout.Infinite, 60000);
        public ReverseJobManagement(ILogger<ReverseJobManagement> logger, IOptions<QueueConfiguration> options, IRedisCacheClient redis)
        {
            _logger = logger;
            _options = options;
            _redis = redis;
            _staticlogger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var now = DateTime.Now;
            var startTime = Convert.ToDateTime(_options.Value.ReverseJobStartTime);
            if (TimeSpan.FromMilliseconds(_options.Value.ReverseJobInterval).TotalDays >= 1)
            {
                var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                startTime = now <= today ? today : today.AddDays(1);
            }
            else
            {
                var dayIntervalMinutes = TimeSpan.FromMilliseconds(_options.Value.ReverseJobInterval).TotalMinutes;
                if (now > startTime)
                    do startTime = startTime.AddMinutes(dayIntervalMinutes); while (startTime < now);
                else
                {
                    var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                    while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes)
                        startTime = startTime.Subtract(timeSpan);
                }
            }
            var dueTime = (int)(startTime - DateTime.Now).TotalMilliseconds;
            _timer.Change(dueTime, _options.Value.ReverseJobInterval);

            _logger.LogInformation($"CachedTransactionManagement job startTime is:{startTime}.");

        }


        private static void DoWork(object state)
        {
            _staticlogger.LogInformation($"CachedTransactionManagement DoWork started at Datetime:{DateTime.Now:yyyy/MM/dd HH:mm:ss}.");
            try
            {
                if (!_runningFlag)
                {
                    RunningSemaphore.WaitOne();
                    _runningFlag = true;
                    RunningSemaphore.Release();
                }
                else
                    _staticlogger.LogWarning("Another Job is Running !!!??", "CachedTransactionManagement Job is in running state.");

                HandleReverseTransactions();

                RunningSemaphore.WaitOne();
                _runningFlag = false;
                RunningSemaphore.Release();
            }
            catch (Exception ex)
            {
                _staticlogger.LogError(ex, ex.Message);
                RunningSemaphore.WaitOne();
                _runningFlag = false;
                RunningSemaphore.Release();
            }

            _staticlogger.LogInformation("CachedTransactionManagement DoWork finished.");
        }


        private static void HandleReverseTransactions()
        {
            _staticlogger.LogInformation($"HandleReverseTransactions function started. Datetime:{DateTime.Now:yyyy/MM/dd HH:mm:ss}.");
            try
            {
               

            }
            catch (Exception ex)
            {
                _staticlogger.LogError(ex,ex.Message);
            }

            _staticlogger.LogInformation("HandleReverseTransactions finished.");
        }
    }
}
