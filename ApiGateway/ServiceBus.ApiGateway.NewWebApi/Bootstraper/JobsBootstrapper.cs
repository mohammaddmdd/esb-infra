using Common.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.NewWebApi.Jobs;
using ServiceBus.JobProvider;
using ServiceBus.JobProvider.Jobs.NodeControlUnit;

namespace ServiceBus.ApiGateway.NewWebApi.Bootstraper;

public class JobsBootstrapper : IJobBootstrapper
{
	private readonly ILogger<JobsBootstrapper> logger;
	private JobManager jobManager;
	private readonly NodeControlUnitConfiguration nodeControlUnitConfiguration;

	public JobsBootstrapper(ILogger<JobsBootstrapper> logger,JobManager jobManager, NodeControlUnitConfiguration nodeControlUnitConfiguration)
	{
		this.logger = logger;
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

		if (SystemSettings.RequestManagerOptions.ThrottleJobEnabled)
			jobManager.Create<RemoveExpireKeysJob>(new JobOptions
			{
				IsRunningMultipleNode = false,
				EndDateTime = DateTime.MaxValue,
				IdentityGroup = "RemoveExpireKeysJob",
				IdentityName = "RemoveExpireKeysJob",
				StartDateTime = DateTime.Now,
				RepeatSchedulCron = SystemSettings.RequestManagerOptions.ThrottleJobCronExpression
			});
		else
			logger.LogInformation("ThrottleJob is disable");

		if (SystemSettings.RequestManagerOptions.RefNumberJobEnabled)
			jobManager.Create<ReferenceNumberGeneratorJob>(new JobOptions
			{
				IsRunningMultipleNode = false,
				EndDateTime = DateTime.MaxValue,
				IdentityGroup = "ReferenceNumberGeneratorJob",
				IdentityName = "ReferenceNumberGeneratorJob",
				StartDateTime = DateTime.Now,
				RepeatSchedulCron = SystemSettings.RequestManagerOptions.RefNumberJobCronExpression
			});
		else
			logger.LogInformation("RefNumGenJob is disable");
	}
}