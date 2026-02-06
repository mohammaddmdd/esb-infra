using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Spi;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.NewWebApi.Jobs;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.HostedServices
{
    public class ThrottleHostedService : IHostedService
    {
        private readonly ILogger<ThrottleHostedService> _logger;
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly IJobFactory _jobFactory;
        public ThrottleHostedService(
            ILogger<ThrottleHostedService> logger,
            ISchedulerFactory schedulerFactory,
            IJobFactory jobFactory)
        {
            _logger = logger;
            _schedulerFactory = schedulerFactory;
            _jobFactory = jobFactory;
        }
        public IScheduler Scheduler { get; set; }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                if (SystemSettings.RequestManagerOptions.ThrottleJobEnabled)
                {
                    Scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
                    Scheduler.JobFactory = _jobFactory;

                    var job = CreateJob(typeof(RemoveExpireKeysJob));
                    var trigger = CreateTrigger(typeof(RemoveExpireKeysJob));
                    await Scheduler.ScheduleJob(job, trigger, cancellationToken);
                    await Scheduler.Start(cancellationToken);
                }
                else
                    _logger.LogInformation("ThrottleJob is disable.");

                _logger.LogInformation("ThrottleJob is finished.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ThrottleJob Start has Error: {ex.Message}");
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            try
            {
                await Scheduler?.Shutdown(cancellationToken);
                _logger.LogInformation("ThrottleJob OnStopped.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ThrottleJob Stop has Error: {ex.Message}");
            }
        }

        private static IJobDetail CreateJob(Type jobType)
        {
            return JobBuilder
                .Create(jobType)
                .WithIdentity(jobType.FullName)
                .WithDescription(jobType.Name)
                .Build();
        }
        private static ITrigger CreateTrigger(Type jobType)
        {
            return TriggerBuilder
                .Create()
                .WithIdentity($"{jobType.FullName}.trigger")
                .WithCronSchedule(SystemSettings.RequestManagerOptions.ThrottleJobCronExpression)
                .WithDescription(SystemSettings.RequestManagerOptions.ThrottleJobCronExpression)
                .Build();
        }
    }
}
