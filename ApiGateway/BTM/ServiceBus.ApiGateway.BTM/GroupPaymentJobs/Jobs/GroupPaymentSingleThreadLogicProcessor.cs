using Microsoft.Extensions.Logging;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;

namespace ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs
{
    public class GroupPaymentSingleThreadLogicProcessor : SingleThreadProcessor<GroupPaymentJobOptions>
    {
        public GroupPaymentSingleThreadLogicProcessor(IServiceProvider services, ILogger<GroupPaymentSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new GroupPaymentJobOptions
            {
                JobEnabled = options.Job.GroupPayment.Enabled,
                JobName = GroupPaymentManagerJob.JobName,
                Interval = options.Job.GroupPayment.Interval,
            };

            JobName = GroupPaymentManagerJob.JobName;
        }
    }
}
