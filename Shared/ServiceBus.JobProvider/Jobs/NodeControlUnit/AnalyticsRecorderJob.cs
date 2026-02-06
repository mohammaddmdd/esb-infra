using Microsoft.Extensions.Logging;
using Quartz;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System;
using System.Threading.Tasks;

namespace ServiceBus.JobProvider.Jobs.NodeControlUnit;

[DisallowConcurrentExecution]
public class AnalyticsRecorderJob : JobBase
{
	private readonly ILogger<AnalyticsRecorderJob> logger;
	private readonly IInfraCacheService cacheService;
	private readonly NodeControlManager nodeControlManager;

	public AnalyticsRecorderJob(
		ILogger<AnalyticsRecorderJob> logger,
		IInfraCacheService cacheService,
		NodeControlManager nodeControlManager,
		JobManager jobManager
		) : base(jobManager)
	{
		this.logger = logger;
		this.cacheService = cacheService;
		this.nodeControlManager = nodeControlManager;
	}

	public override async Task ExecuteActionAsync(IJobExecutionContext context)
	{
		try
		{
			nodeControlManager.UpdateUsage();
			var nodeDetail = nodeControlManager.GetNodeDetail();
			await cacheService.SetNodeControlStateAsync(CacheKeys.NCU_Analytics(nodeDetail.NodeKey), nodeDetail, null);
			//cacheService.GetAsync()
		}
		catch (Exception ex)
		{

		}
	}
}
