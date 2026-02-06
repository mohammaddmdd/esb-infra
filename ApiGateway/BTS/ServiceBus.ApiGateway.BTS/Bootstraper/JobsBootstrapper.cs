using Common.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.JobProvider;
using ServiceBus.JobProvider.Jobs.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTS.Bootstraper;

public class JobsBootstrapper : IJobBootstrapper
{
	private JobManager jobManager;
	private readonly NodeControlUnitConfiguration nodeControlUnitConfiguration;

	public JobsBootstrapper(JobManager jobManager, NodeControlUnitConfiguration nodeControlUnitConfiguration)
	{
		this.jobManager = jobManager;
		this.nodeControlUnitConfiguration = nodeControlUnitConfiguration;
	}

	public void Wireup()
	{
		jobManager.InitJobManager();

		if (nodeControlUnitConfiguration.AnalyticsLogEnabled)
			jobManager.Create<AnalyticsRecorderJob>(new JobOptions
			{
				IsRunningMultipleNode = true,
				EndDateTime = DateTime.MaxValue,
				IdentityGroup = "AnalyticsRecorderJob",
				IdentityName = "AnalyticsRecorderJob",
				StartDateTime = DateTime.Now,
				RepeatSchedulInterval = TimeSpan.FromMilliseconds(nodeControlUnitConfiguration.AnalyticsLogInterval)
			});

		if (nodeControlUnitConfiguration.HealthCheckConsumersEnabled)
			jobManager.Create<HealthCheckConsumersJob>(new JobOptions
			{
				IsRunningMultipleNode = true,
				EndDateTime = DateTime.MaxValue,
				IdentityGroup = "HealthCheckConsumersJob",
				IdentityName = "HealthCheckConsumersJob",
				StartDateTime = DateTime.Now.AddMilliseconds(nodeControlUnitConfiguration.HealthCheckConsumersStartAfter),
				RepeatSchedulInterval = TimeSpan.FromMilliseconds(nodeControlUnitConfiguration.HealthCheckConsumersInterval)
			});
	}
}