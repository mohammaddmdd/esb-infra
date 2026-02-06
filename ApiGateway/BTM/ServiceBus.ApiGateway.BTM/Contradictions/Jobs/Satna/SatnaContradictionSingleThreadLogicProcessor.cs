using Microsoft.Extensions.Logging;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna
{
    public class SatnaContradictionSingleThreadLogicProcessor : SingleThreadProcessor<SatnaContradictionJobOptions>
    {
        public SatnaContradictionSingleThreadLogicProcessor(IServiceProvider services, ILogger<SatnaContradictionSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new SatnaContradictionJobOptions
            {
                JobEnabled = options.Job.SatnaContradiction.Enabled,
                JobName = SatnaContradictionManagerJob.JobName,
                Interval = options.Job.SatnaContradiction.Interval,
            };

            JobName = SatnaContradictionManagerJob.JobName;
        }
    }
}
