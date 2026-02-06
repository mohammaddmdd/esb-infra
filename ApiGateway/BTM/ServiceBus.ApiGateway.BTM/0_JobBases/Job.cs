using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;

namespace ServiceBus.ApiGateway.BTM.JobBases
{
    public abstract class Job<TJob, TServiceOptions> where TServiceOptions : IJobOptions
    {
        public static string JobName;

        protected int _interval;
        protected DateTime _startTime;
        private readonly ITimerRunner<TServiceOptions> _timerRunner;
        private readonly ILogger<Job<TJob, TServiceOptions>> _logger;

        protected Job(ILogger<Job<TJob, TServiceOptions>> logger, ITimerRunner<TServiceOptions> timerProcessRunner,
            string jobName, DateTime startTime, int interval)
        {
            _logger = logger;
            _timerRunner = timerProcessRunner;
            JobName = jobName;
            _startTime = startTime;
            _interval = interval;

        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"{JobName} running.");

            _timerRunner.ConfigAndTriggerTimer(_startTime, _interval);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"{JobName} is stopping.");

            _timerRunner?.Stop();

            return Task.CompletedTask;
        }
    }
}
