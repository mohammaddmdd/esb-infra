using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.JobProvider;
using ServiceBus.JobProvider.Jobs.NodeControlUnit;

namespace ServiceBus.Dashboard.UI.Bootstraper;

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
	}
}