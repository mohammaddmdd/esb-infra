using System;
using System.Globalization;
using System.Threading;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.JobBases.Timer
{
    public abstract class TimerRunner<T> : ITimerRunner<T>, IDisposable where T : IJobOptions
    {
        private readonly ILogger<TimerRunner<T>> _logger;
        protected ISingleThreadProcessor<T> Processor;
        private readonly NodeControlManager nodeControlManager;
        private System.Threading.Timer _timer;

        protected TimerRunner(ILogger<TimerRunner<T>> logger, ISingleThreadProcessor<T> singleThreadProcessor, NodeControlManager nodeControlManager)
        {
            _logger = logger;
            Processor = singleThreadProcessor;
            this.nodeControlManager = nodeControlManager;
        }

        public void ConfigAndTriggerTimer(DateTime startTime, int interval)
        {
            try
            {
                var now = DateTime.Now;
                var calculatedStartTime = startTime;
                if (TimeSpan.FromMilliseconds(interval).TotalDays >= 1)
                {
                    var today = now.Date.AddMinutes(calculatedStartTime.TimeOfDay.TotalMinutes);
                    calculatedStartTime = now <= today ? today : today.AddDays(1);
                }
                else
                {
                    var dayIntervalMinutes = TimeSpan.FromMilliseconds(interval).TotalMinutes;
                    if (now > calculatedStartTime)
                        do calculatedStartTime = calculatedStartTime.AddMinutes(dayIntervalMinutes);
                        while (calculatedStartTime < now);
                    else
                    {
                        var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                        while (calculatedStartTime > now && calculatedStartTime.Subtract(now).TotalMinutes >= dayIntervalMinutes) calculatedStartTime = calculatedStartTime.Subtract(timeSpan);
                    }
                }

                var dueTime = calculatedStartTime - DateTime.Now;

                _timer = new System.Threading.Timer(CallBackAsync, null, dueTime, TimeSpan.FromMilliseconds(interval));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{Processor.JobName} running.");
                throw;
            }

        }

        private async void CallBackAsync(object state)
        {
            if (nodeControlManager.IsProcessingLocked())
                _logger.LogInformation($"{Processor.JobName} locked.");
            else
                await Processor.Process(state);
        }

        public void Stop()
        {
            _timer?.Change(Timeout.Infinite, 0);
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}