using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
//using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators
{
    public class MultiNodeActivatorSingleThreadLogicProcessor : SingleThreadProcessor<MultiNodeActivatorOptions>
    {
        public MultiNodeActivatorSingleThreadLogicProcessor(IServiceProvider services,
            ILogger<MultiNodeActivatorSingleThreadLogicProcessor> logger)//, Options options)
            : base(services, logger)
        {
            ServiceOptions = new MultiNodeActivatorOptions
            {
                JobEnabled = true//options.Job.MultiNode.Enabled,
            };

            JobName = MultiNodeJob.JobName;
        }

        //public override string JobName { get; }
    }
}
