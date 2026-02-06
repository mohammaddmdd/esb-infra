using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocForPasargadToPod
{
    public class IssueDocForPasargadToPodContradictionTimerRunner : TimerRunner<IssueDocForPasargadToPodContradictionJobOptions>
    {
        public IssueDocForPasargadToPodContradictionTimerRunner(ILogger<IssueDocForPasargadToPodContradictionTimerRunner> logger,
            ISingleThreadProcessor<IssueDocForPasargadToPodContradictionJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }

}
}
