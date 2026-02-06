using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs
{
    public class ReverseJobInfoJob : Job<ReverseJobInfoJob, ReverseJobInfoOptions>, INodeJob
    {
        public new const string JobName = "RevJobInfoSrv";
        public ReverseJobInfoJob(ILogger<Job<ReverseJobInfoJob, ReverseJobInfoOptions>> logger,
            ITimerRunner<ReverseJobInfoOptions> timerProcessRunner, Options options) 
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.ReverseJobInfo.StartTime,
                  options.Job.ReverseJobInfo.Interval) { }
    }
}
