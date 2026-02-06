using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.PodPayaTransfer
{
    public class PodPayaTransferContradictionSingleThreadLogicProcessor : SingleThreadProcessor<PodPayaTransferContradictionJobOptions>
    {
        public PodPayaTransferContradictionSingleThreadLogicProcessor(IServiceProvider services,
            ILogger<PodPayaTransferContradictionSingleThreadLogicProcessor> logger, Options options)
                   : base(services, logger)
        {
            ServiceOptions = new PodPayaTransferContradictionJobOptions
            {
                JobEnabled = options.Job.PodPayaTransferContradiction.Enabled,
                JobName = PodPayaTransferContradictionManagerJob.JobName,
                Interval = options.Job.PodPayaTransferContradiction.Interval,
            };

            JobName = PodPayaTransferContradictionManagerJob.JobName;
        }
    }
}