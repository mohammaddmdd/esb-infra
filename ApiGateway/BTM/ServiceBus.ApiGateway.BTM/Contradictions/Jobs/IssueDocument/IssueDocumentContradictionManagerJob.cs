using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocument
{
    public class IssueDocumentContradictionManagerJob  : Job<IssueDocumentContradictionManagerJob, IssueDocumentContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "IssueDocumentContradictionMgrSrv";
        public IssueDocumentContradictionManagerJob(ILogger<Job<IssueDocumentContradictionManagerJob, IssueDocumentContradictionJobOptions>> logger,
            ITimerRunner<IssueDocumentContradictionJobOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.IssueDocumentContradiction.StartTime,
                  options.Job.IssueDocumentContradiction.Interval)
        { }
    }
}
