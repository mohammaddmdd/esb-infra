using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna
{
    public class SatnaContradictionManagerJob : Job<SatnaContradictionManagerJob, SatnaContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "SatnaContradictionMgrSrv";
        public SatnaContradictionManagerJob(ILogger<Job<SatnaContradictionManagerJob, SatnaContradictionJobOptions>> logger,
            ITimerRunner<SatnaContradictionJobOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.SatnaContradiction.StartTime,
                  options.Job.SatnaContradiction.Interval)
        { }
    }
}
