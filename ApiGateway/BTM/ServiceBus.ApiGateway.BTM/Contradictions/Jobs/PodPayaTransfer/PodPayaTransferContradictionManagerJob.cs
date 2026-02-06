using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.PodPayaTransfer
{
    public class PodPayaTransferContradictionManagerJob : Job<PodPayaTransferContradictionManagerJob, PodPayaTransferContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "PodPayaTransferContradictionMgrSrv";

        public PodPayaTransferContradictionManagerJob(ILogger<Job<PodPayaTransferContradictionManagerJob, PodPayaTransferContradictionJobOptions>> logger,
            ITimerRunner<PodPayaTransferContradictionJobOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.PodPayaTransferContradiction.StartTime,
                  options.Job.PodPayaTransferContradiction.Interval)
        { }
    }
}