using Microsoft.Extensions.DependencyInjection;
using Quartz;
using ServiceBus.JobProvider.Jobs.NodeControlUnit;

namespace ServiceBus.JobProvider;

public static class JobManagerExtentions
{
	public static IServiceCollection AddJobManager<T>(this IServiceCollection services) where T : class, IJobBootstrapper
	{
		services.AddSingleton<JobTriggerController>();
		services.AddSingleton<HealthCheckConsumersJob>();
		services.AddSingleton<IJobBootstrapper, T>();
		services.AddSingleton<JobManager>();
		services.AddQuartz();
		services.AddQuartzHostedService(opt =>
		{
			opt.WaitForJobsToComplete = true;
		});

		return services;
	}
}
