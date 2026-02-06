using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.LoanSettlement
{
    public class LoanSettlementContradictionTimerRunner : TimerRunner<LoanSettlementContradictionJobOptions>
    {
        public LoanSettlementContradictionTimerRunner(ILogger<LoanSettlementContradictionTimerRunner> logger,
            ISingleThreadProcessor<LoanSettlementContradictionJobOptions> singleThreadProcessor,
            NodeControlManager nodeControlManager)
    : base(logger, singleThreadProcessor, nodeControlManager) { }

    }
}
