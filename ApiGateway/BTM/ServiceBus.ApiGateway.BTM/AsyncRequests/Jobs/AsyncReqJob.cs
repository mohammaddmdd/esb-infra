using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class AsyncReqJob : Job<AsyncReqJob, AsyncReqOptions>, INodeJob
    {
        public new const string JobName = "AsyncReqSrv";

        public AsyncReqJob(ILogger<Job<AsyncReqJob, AsyncReqOptions>> logger,
            ITimerRunner<AsyncReqOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.AsyncReq.StartTime,
                  options.Job.AsyncReq.Interval) { }
       
    }
}
