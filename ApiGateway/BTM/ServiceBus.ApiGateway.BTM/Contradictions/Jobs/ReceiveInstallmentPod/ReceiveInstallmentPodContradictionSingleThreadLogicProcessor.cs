using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.ReceiveInstallmentPod
{
    public class ReceiveInstallmentPodContradictionSingleThreadLogicProcessor : SingleThreadProcessor<ReceiveInstallmentPodContradictionJobOptions>
    {
        public ReceiveInstallmentPodContradictionSingleThreadLogicProcessor(IServiceProvider services, ILogger<ReceiveInstallmentPodContradictionSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new ReceiveInstallmentPodContradictionJobOptions
            {
                JobEnabled = options.Job.ReceiveInstallmentPodContradiction.Enabled,
                JobName = ReceiveInstallmentPodContradictionManagerJob.JobName,
                Interval = options.Job.ReceiveInstallmentPodContradiction.Interval,
            };

            JobName = ReceiveInstallmentPodContradictionManagerJob.JobName;
        }
    }
}