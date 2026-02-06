using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocForPasargadToPod
{
    public class IssueDocForPasargadToPodContradictionManagerJob : Job<IssueDocForPasargadToPodContradictionManagerJob, IssueDocForPasargadToPodContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "IssueDocForPasargadToPodContradictionMgrSrv";
        public IssueDocForPasargadToPodContradictionManagerJob(ILogger<Job<IssueDocForPasargadToPodContradictionManagerJob, IssueDocForPasargadToPodContradictionJobOptions>> logger,
            ITimerRunner<IssueDocForPasargadToPodContradictionJobOptions> timerProcessRunner, Options options )
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.IssueDocForPasargadToPodContradiction.StartTime,
                  options.Job.IssueDocForPasargadToPodContradiction.Interval)
        { }
    }
}
