//using Microsoft.Extensions.Logging;
//using Quartz.Spi;
//using Quartz;
//using ServiceBus.ApiGateway.Core.Business.Options;
//using System.Threading;
//using System;
//using Microsoft.Extensions.Hosting;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Business.Quartzes;

//namespace ServiceBus.ApiGateway.NewWebApi.HostedServices
//{
//    public class ReferenceNumberGeneratorHostedService : IHostedService
//    {
//        private readonly ILogger<ReferenceNumberGeneratorHostedService> _logger;
//        private readonly ISchedulerFactory _schedulerFactory;
//        private readonly IJobFactory _jobFactory;

//        public ReferenceNumberGeneratorHostedService(
//            ILogger<ReferenceNumberGeneratorHostedService> logger,
//            ISchedulerFactory schedulerFactory,
//            IJobFactory jobFactory)
//        {
//            _logger = logger;
//            _schedulerFactory = schedulerFactory;
//            _jobFactory = jobFactory;
//        }
//        public IScheduler Scheduler { get; set; }

//        public async Task StartAsync(CancellationToken cancellationToken)
//        {            
//            try
//            {
//                if (SystemSettings.RequestManagerOptions.RefNumberJobEnabled)
//                {
//                    Scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
//                    Scheduler.JobFactory = _jobFactory;

//                    var job = CreateJob(typeof(ReferenceNumberGeneratorJob));
//                    var trigger = CreateTrigger(typeof(ReferenceNumberGeneratorJob));
//                    await Scheduler.ScheduleJob(job, trigger, cancellationToken);
//                    await Scheduler.Start(cancellationToken);
//                }
//                else
//                    _logger.LogInformation("RefNumGenJob disable");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RefNumGenJobStart Error: {ex.Message}");
//            }

//            _logger.LogInformation("RefNumGenJobDone");
//        }

//        public async Task StopAsync(CancellationToken cancellationToken)
//        {
//            try
//            {
//                await Scheduler?.Shutdown(cancellationToken);
//                _logger.LogInformation("RefNumGenJob OnStopped.");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RefNumGenJob Stop Error: {ex.Message}");
//            }
//        }

//        private static IJobDetail CreateJob(Type jobType)
//        {
//            return JobBuilder
//                .Create(jobType)
//                .WithIdentity(jobType.FullName)
//                .WithDescription(jobType.Name)
//                .Build();
//        }

//        private static ITrigger CreateTrigger(Type jobType)
//        {
//            return TriggerBuilder
//                .Create()
//                .WithIdentity($"{jobType.FullName}.trigger")
//                .WithCronSchedule(SystemSettings.RequestManagerOptions.RefNumberJobCronExpression)
//                .WithDescription(SystemSettings.RequestManagerOptions.RefNumberJobCronExpression)
//                .Build();
//        }
//    }
//}
