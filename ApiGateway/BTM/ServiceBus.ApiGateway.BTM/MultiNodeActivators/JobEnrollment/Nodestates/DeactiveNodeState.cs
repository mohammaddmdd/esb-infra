using System.Collections.Generic;
using System.Threading;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment.Nodestates
{
    public class DeactiveNodeState : NodeActivationState
    {
        public DeactiveNodeState() { }

        public DeactiveNodeState(List<INodeJob> jobs)
        {
            var token = new CancellationToken();
            jobs.ForEach(job => job.StopAsync(token));
        }

        public override NodeActivationState Activate(List<INodeJob> jobs)
        {
            return new ActiveNodeState(jobs);
        }
    }
}
