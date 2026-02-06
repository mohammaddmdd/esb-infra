using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators
{
    public class MultiNodeJob : Job<MultiNodeJob, MultiNodeActivatorOptions>, IHostedService
    {
        public new const string JobName = "MultiNodeActivator";
        public MultiNodeJob(ILogger<Job<MultiNodeJob, MultiNodeActivatorOptions>> logger, 
            ITimerRunner<MultiNodeActivatorOptions> timerProcessRunner, Options options, 
            JobEnroller jobEnroller)
            : base(logger, 
                  timerProcessRunner,
                  JobName,
                  options.Job.MultiNode.StartTime,
                  options.Job.MultiNode.NodeActivationInterval)
        {
            jobEnroller.Enroll();
        }
    }
}
