using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs
{
    public class GroupPaymentManagerJob :  Job<GroupPaymentManagerJob, GroupPaymentJobOptions>, INodeJob
    {
        public new const string JobName = "GroupPaymentMgrSrv";
        public GroupPaymentManagerJob(ILogger<Job<GroupPaymentManagerJob, GroupPaymentJobOptions>> logger,
            ITimerRunner<GroupPaymentJobOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  "GroupPaymentMgrSrv",
                  options.Job.GroupPayment.StartTime,
                  options.Job.GroupPayment.Interval)
        { }
    }
}
