using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs
{
	public class ReverseJobInfoSingleThreadLogicProcessor : SingleThreadProcessor<ReverseJobInfoOptions>
	{
		public ReverseJobInfoSingleThreadLogicProcessor(IServiceProvider services, ILogger<ReverseJobInfoSingleThreadLogicProcessor> logger, Options options)
			: base(services, logger)
		{
			ServiceOptions = new ReverseJobInfoOptions
			{
				JobEnabled = options.Job.ReverseJobInfo.Enabled,
				MaxReversePerRunningJob = options.Job.ReverseJobInfo.MaxReversePerRunningJob,
				MaxTryCount = options.Job.ReverseJobInfo.MaxTryCount,
				IntervalCoefficient = options.Job.ReverseJobInfo.IntervalCoefficient,
				Interval = options.Job.ReverseJobInfo.Interval,
				DatabaseAdditionalDelayTime = options.Job.ReverseJobInfo.DatabaseAdditionalDelayTime,
				Timeout = options.Job.ReverseJobInfo.Timeout,
			};

			JobName = ReverseJobInfoJob.JobName;
		}
	}
}