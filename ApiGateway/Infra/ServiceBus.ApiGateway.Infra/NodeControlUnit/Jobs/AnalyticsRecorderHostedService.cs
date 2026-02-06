using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Spi;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit.Jobs;

//public class NodeControlManagerHostedService : IHostedService
//{
//	private readonly ILogger<NodeControlManagerHostedService> logger;
//	private readonly NodeControlUnitConfiguration nodeControlUnitConfiguration;
//	private readonly ISchedulerFactory schedulerFactory;
//	private readonly IJobFactory jobFactory;
//	IScheduler AnalyticsScheduler { get; set; }
//	IScheduler HealthCheckConsumersScheduler { get; set; }

//	public NodeControlManagerHostedService(
//		ILogger<NodeControlManagerHostedService> logger,
//		NodeControlUnitConfiguration nodeControlUnitConfiguration,
//		ISchedulerFactory schedulerFactory,
//		IJobFactory jobFactory)
//	{
//		this.logger = logger;
//		this.nodeControlUnitConfiguration = nodeControlUnitConfiguration;
//		this.schedulerFactory = schedulerFactory;
//		this.jobFactory = jobFactory;
//	}

//	public async Task StartAsync(CancellationToken cancellationToken)
//	{
//		try
//		{
//			logger.LogInformation("NodeControlManagerHostedService starting");

//			if (nodeControlUnitConfiguration.AnalyticsLogEnabled)
//			{
//				AnalyticsScheduler = await schedulerFactory.GetScheduler(cancellationToken);
//				AnalyticsScheduler.JobFactory = jobFactory;

//				var job = CreateJob(typeof(AnalyticsRecorderJob));
//				var trigger = CreateTrigger(typeof(AnalyticsRecorderJob), nodeControlUnitConfiguration.AnalyticsLogInterval);
//				await AnalyticsScheduler.ScheduleJob(job, trigger, cancellationToken);
//				await AnalyticsScheduler.Start(cancellationToken);

//				logger.LogInformation("AnalyticsRecorderJob started");
//			}
//			else
//				logger.LogInformation("AnalyticsRecorderJob disabled from config");

//			//if (nodeControlUnitConfiguration.HealthCheckConsumersEnabled)
//			//{
//			//	HealthCheckConsumersScheduler = await schedulerFactory.GetScheduler(cancellationToken);
//			//	HealthCheckConsumersScheduler.JobFactory = jobFactory;

//			//	var job = CreateJob(typeof(HealthCheckConsumersJob));
//			//	var trigger = CreateTrigger(typeof(HealthCheckConsumersJob), nodeControlUnitConfiguration.HealthCheckConsumersInterval);
//			//	await HealthCheckConsumersScheduler.ScheduleJob(job, trigger, cancellationToken);
//			//	await HealthCheckConsumersScheduler.Start(cancellationToken);

//			//	logger.LogInformation("HealthCheckConsumersJob started");
//			//}
//			//else
//			//	logger.LogInformation("HealthCheckConsumersJob disabled from config");
//		}
//		catch (Exception ex)
//		{
//			logger.LogError(ex, $"NodeControlManagerHostedService starting has Error: {ex.Message}");
//		}
//	}

//	public async Task StopAsync(CancellationToken cancellationToken)
//	{
//		try
//		{
//			await AnalyticsScheduler?.Shutdown(cancellationToken);
//			await HealthCheckConsumersScheduler?.Shutdown(cancellationToken);
//			logger.LogInformation("NodeControlManagerHostedService stoped");
//		}
//		catch (Exception ex)
//		{
//			logger.LogError(ex, $"NodeControlManagerHostedService stoping has Error: {ex.Message}");
//		}
//	}

//	private IJobDetail CreateJob(Type jobType)
//	{
//		return JobBuilder
//			.Create(jobType)
//			.WithIdentity(jobType.FullName)
//			.WithDescription(jobType.Name)
//			.Build();
//	}
//	private ITrigger CreateTrigger(Type jobType, int interval)
//	{
//		return TriggerBuilder
//			.Create()
//			.WithIdentity($"{jobType.FullName}.trigger")
//			.WithSimpleSchedule(x => x
//					.WithIntervalInSeconds(interval / 1000)
//					.RepeatForever())
//			.Build();
//	}
//}
