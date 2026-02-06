using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;

public class AsyncInquiryJob : Job<AsyncInquiryJob, AsyncInquiryOptions>, INodeJob
{
    public new const string JobName = "AsyncInquirySrv";

    public AsyncInquiryJob(ILogger<Job<AsyncInquiryJob, AsyncInquiryOptions>> logger,
        ITimerRunner<AsyncInquiryOptions> timerProcessRunner, Options options)
        : base(logger,
              timerProcessRunner,
              JobName,
              options.Job.AsyncInquiry.StartTime,
              options.Job.AsyncInquiry.Interval)
    { }

}

public class AsyncInquiryRegisterFileJob : Job<AsyncInquiryRegisterFileJob, AsyncInquiryRegisterFileOptions>, INodeJob
{
    public new const string JobName = "AsyncInquiryRegisterFileSrv";

    public AsyncInquiryRegisterFileJob(ILogger<Job<AsyncInquiryRegisterFileJob, AsyncInquiryRegisterFileOptions>> logger,
        ITimerRunner<AsyncInquiryRegisterFileOptions> timerProcessRunner, Options options)
        : base(logger,
              timerProcessRunner,
              JobName,
              options.Job.AsyncInquiry.StartTime,
              options.Job.AsyncInquiry.Interval)
    { }

}
