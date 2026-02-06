using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Paya
{
    public class PayaContradictionManagerJob : Job<PayaContradictionManagerJob, PayaContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "PayaContradictionMgrSrv";
        public PayaContradictionManagerJob(ILogger<Job<PayaContradictionManagerJob, PayaContradictionJobOptions>> logger,
            ITimerRunner<PayaContradictionJobOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.PayaContradiction.StartTime,
                  options.Job.PayaContradiction.Interval)
        { }
    }
}
