using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Ard.Jobs
{
    public class ArdSingleThreadLogicProcessor : SingleThreadProcessor<ArdJobOptions>
    {
        public ArdSingleThreadLogicProcessor(IServiceProvider services, ILogger<ArdSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new ArdJobOptions
            {
                MaximumCareTime = options.Job.Ard.MaximumCareTime,
                JobEnabled = options.Job.Ard.Enabled,
                JobName = ArdManagerJob.JobName,
                IntervalCoefficient = options.Job.Ard.IntervalCoefficient,
                Interval = options.Job.Ard.Interval,
                DatabaseAdditionalDelayTime = options.Job.Ard.DatabaseAdditionalDelayTime
            };

            JobName = ArdManagerJob.JobName;
        }

        //public override string JobName { get; }
    }
}
