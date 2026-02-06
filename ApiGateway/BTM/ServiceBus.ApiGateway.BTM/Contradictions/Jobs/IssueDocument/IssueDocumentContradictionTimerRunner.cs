using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocument
{
    public class IssueDocumentContradictionTimerRunner : TimerRunner<IssueDocumentContradictionJobOptions>
    {
        public IssueDocumentContradictionTimerRunner(ILogger<IssueDocumentContradictionTimerRunner> logger, ISingleThreadProcessor<IssueDocumentContradictionJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }

    }
}
