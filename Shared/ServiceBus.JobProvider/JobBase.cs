using Quartz;
using System.Diagnostics;

namespace ServiceBus.JobProvider;

public abstract class JobBase : IJob
{
	protected readonly JobManager jobManager;
	private JobOptions opions;
	Stopwatch stopwatch = new Stopwatch();

	public JobBase(JobManager jobManager)
	{
		this.jobManager = jobManager;
	}

	public async Task Execute(IJobExecutionContext context)
	{
		stopwatch.Start();
		if (opions is null)
			opions = (JobOptions)context.JobDetail.JobDataMap.Get("JobOption");

		await ExecuteActionAsync(context);

		stopwatch.Stop();
		SetDataToNodeControl($"duration", $"{stopwatch.ElapsedMilliseconds} ms");
		stopwatch.Restart();
	}

	public void SetDataToNodeControl(string key, string value)
		=> jobManager.SetDataToNodeControl($"{opions.IdentityName}_{key}", value);

	public void IncreaseNodeControlRequest(int count = 1)
	   => jobManager.IncreaseNodeControlRequest($"{opions.IdentityName}", count);

	public void DecreaseNodeControlRequest(int count = 1)
		=> jobManager.DecreaseNodeControlRequest($"{opions.IdentityName}", count);

	public abstract Task ExecuteActionAsync(IJobExecutionContext context);
}
