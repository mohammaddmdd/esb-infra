using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.LoanSettlement
{
    public class LoanSettlementContradictionManagerJob : Job<LoanSettlementContradictionManagerJob, LoanSettlementContradictionJobOptions>, INodeJob
    {
        public new const string JobName = "LoanSettlementContradictionMgrSrv";
        public LoanSettlementContradictionManagerJob(ILogger<Job<LoanSettlementContradictionManagerJob, LoanSettlementContradictionJobOptions>> logger,
            ITimerRunner<LoanSettlementContradictionJobOptions> timerProcessRunner, Configs.Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.LoanSettlementContradiction.StartTime,
                  options.Job.LoanSettlementContradiction.Interval)
        { }
    }
}
