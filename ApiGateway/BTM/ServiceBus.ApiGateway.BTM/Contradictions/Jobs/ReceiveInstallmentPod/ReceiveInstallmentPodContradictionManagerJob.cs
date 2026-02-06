using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;


namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.ReceiveInstallmentPod
{
    public class ReceiveInstallmentPodContradictionManagerJob : Job<ReceiveInstallmentPodContradictionManagerJob, ReceiveInstallmentPodContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "ReceiveInstallmentPodContradictionMgrSrv";
        public ReceiveInstallmentPodContradictionManagerJob(ILogger<Job<ReceiveInstallmentPodContradictionManagerJob, ReceiveInstallmentPodContradictionJobOptions>> logger,
            ITimerRunner<ReceiveInstallmentPodContradictionJobOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.ReceiveInstallmentPodContradiction.StartTime,
                  options.Job.ReceiveInstallmentPodContradiction.Interval)
        { }
    }
}