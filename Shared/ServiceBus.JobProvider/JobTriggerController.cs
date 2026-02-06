using Quartz;

namespace ServiceBus.JobProvider;

public class JobTriggerController : JobBase
{
	public JobTriggerController(JobManager jobManager)
		: base(jobManager) { }

	public override async Task ExecuteActionAsync(IJobExecutionContext context)
	{
		foreach (var item in jobManager.singleRunningTriggers.ToList())
		{
			bool isAcc = await jobManager.IsAcquired(item.jobKey);
			await jobManager.SingleJobScheduleManager(item.jobKey, !isAcc ? JobStateCommand.UnSchedule : JobStateCommand.Schedule);
		}
	}
}
