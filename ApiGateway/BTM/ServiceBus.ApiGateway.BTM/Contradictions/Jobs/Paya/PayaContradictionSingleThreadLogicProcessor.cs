using Microsoft.Extensions.Logging;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Paya
{
    public class PayaContradictionSingleThreadLogicProcessor : SingleThreadProcessor<PayaContradictionJobOptions>
    {
        public PayaContradictionSingleThreadLogicProcessor(IServiceProvider services, ILogger<PayaContradictionSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new PayaContradictionJobOptions
            {
                JobEnabled = options.Job.PayaContradiction.Enabled,
                JobName = PayaContradictionManagerJob.JobName,
                Interval = options.Job.PayaContradiction.Interval,
            };

            JobName = PayaContradictionManagerJob.JobName;
        }
    }
}
