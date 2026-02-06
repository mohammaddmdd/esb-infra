using Microsoft.Extensions.Logging;
using Quartz;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.JobProvider;

public class JobManager
{
	internal readonly ILogger<JobManager> logger;
	private readonly ISchedulerFactory schedulerFactory;
	private readonly IInfraCacheService cacheService;
	private readonly NodeControlManager nodeControlManager;
	internal List<(string jobKey, IJobDetail jobDetail, ITrigger trigger, JobOptions jobOpions, Action onScheduled, Action onUnScheduled)> singleRunningTriggers = new();

	public JobManager(
		ILogger<JobManager> logger,
		ISchedulerFactory schedulerFactory,
		IInfraCacheService cacheService,
		NodeControlManager nodeControlManager)
	{
		this.logger = logger;
		this.schedulerFactory = schedulerFactory;
		this.cacheService = cacheService;
		this.nodeControlManager = nodeControlManager;

		//CreateJobManager();
	}

	public void InitJobManager()
	{
		Create<JobTriggerController>(new JobOptions
		{
			StartDateTime = DateTime.Now,
			EndDateTime = DateTime.Now.AddYears(5),
			RepeatSchedulInterval = TimeSpan.FromSeconds(3),
			IsRunningMultipleNode = true,
			IdentityName = "JobTriggerController",
			IdentityGroup = "JobTriggerController",
		});
	}

	public async void Create<T>(JobOptions jobOpions, Action onScheduled = null, Action onUnScheduled = null) where T : JobBase
	{
		string jobKey = $"{jobOpions.IdentityName}_Job";
		logger.LogInformation($"creating job[{jobKey}] on node: {nodeControlManager.GetNodeKey()} with options: {jobOpions.ToSafeJson()}");

		IJobDetail jobDetail = JobBuilder.Create<T>()
			.WithIdentity(name: jobKey, group: $"{jobOpions.IdentityGroup}")
			.DisallowConcurrentExecution()
			.Build();
		jobDetail.JobDataMap.Add("JobOption", jobOpions);

		string triggerKey = $"{jobOpions.IdentityName}_Trigger";
		var builer = TriggerBuilder.Create()
		.WithIdentity(name: triggerKey, group: $"{jobOpions.IdentityGroup}")
		.EndAt(jobOpions.EndDateTime);

		if (!string.IsNullOrWhiteSpace(jobOpions.RepeatSchedulCron))
			builer = builer.WithCronSchedule(jobOpions.RepeatSchedulCron);
		else
			builer = builer
				.StartAt(jobOpions.StartDateTime)
				.WithSimpleSchedule(x => x
					.WithIntervalInSeconds((int)jobOpions.RepeatSchedulInterval.TotalSeconds)
					.RepeatForever());

		ITrigger trigger = builer.Build();
		var scheduler = await schedulerFactory.GetScheduler();

		var trgKey = new TriggerKey(triggerKey, jobOpions.IdentityGroup);

		nodeControlManager.RegisterCounter(RequestType.Job, jobOpions.IdentityName);
		if (jobOpions.IsRunningMultipleNode)
		{
			var a = $"{jobOpions.IdentityGroup} ++ {jobOpions.IdentityGroup + jobOpions.IdentityName}";
			await scheduler.ScheduleJob(jobDetail, trigger);
			logger.LogInformation($"created and scheduled job[{jobKey}] on node: {nodeControlManager.GetNodeKey()}");
		}
		else
		{
			singleRunningTriggers.Add((jobKey, jobDetail, trigger, jobOpions, onScheduled, onUnScheduled));
			logger.LogInformation($"created and wait for SingleJobScheduler job: [{jobKey}] on node: {nodeControlManager.GetNodeKey()}");
		}
	}

	internal async Task SingleJobScheduleManager(string jobKey, JobStateCommand stateCommand)
	{
		var item = singleRunningTriggers.Where(m => m.jobKey == jobKey).FirstOrDefault();
		if (item.trigger != null && item.jobDetail != null)
		{
			IScheduler scheduler = await schedulerFactory.GetScheduler();
			if (stateCommand == JobStateCommand.Schedule)
			{
				var trigState = await scheduler.GetTriggerState(new TriggerKey(item.trigger.Key.Name, item.trigger.Key.Group));
				if (trigState == TriggerState.None)
				{
					await scheduler.ScheduleJob(item.jobDetail, item.trigger);
					logger.LogInformation($"scheduled job[{jobKey}] on node: {nodeControlManager.GetNodeKey()}");
					if (item.onScheduled != null)
					{
						item.onScheduled();
						logger.LogInformation($"onScheduled job[{jobKey}] on node: {nodeControlManager.GetNodeKey()} called.");
					}
				}
				nodeControlManager.AddOption(jobKey, "true");
			}
			else if (stateCommand == JobStateCommand.UnSchedule)
			{
				var trigState = await scheduler.GetTriggerState(new TriggerKey(item.trigger.Key.Name, item.trigger.Key.Group));
				if (trigState != TriggerState.None)
				{
					logger.LogInformation($"unscheduled job[{jobKey}] on node: {nodeControlManager.GetNodeKey()}");
					if (item.onUnScheduled != null)
					{
						item.onUnScheduled();
						logger.LogInformation($"onUnScheduled job[{jobKey}] on node: {nodeControlManager.GetNodeKey()} called.");
					}
				}
				var isDeactiveted = await scheduler.UnscheduleJob(new TriggerKey(item.trigger.Key.Name, item.trigger.Key.Group));
				logger.LogTrace($"try to unschedule: {isDeactiveted} job[{jobKey}] on node: {nodeControlManager.GetNodeKey()}");
				nodeControlManager.AddOption(jobKey, "false");
			}
		}
	}

	internal async Task<bool> IsAcquired(string jobKey) =>
		 await cacheService.TryAcquiredAsync(jobKey, nodeControlManager.GetNodeKey(), 120);

	public void SetDataToNodeControl(string key, string value)
		=> nodeControlManager.AddOption(key, value);

	public void IncreaseNodeControlRequest(string jobIdentityName, int count = 1)
		=> nodeControlManager.IncreaseRequestCount(jobIdentityName, count);

	public void DecreaseNodeControlRequest(string jobIdentityName, int count = 1)
		=> nodeControlManager.DecreaseRequestCount(jobIdentityName, count);
}
