using System.Collections.Generic;
using System.Threading;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment.Nodestates
{
    public class ActiveNodeState : NodeActivationState
    {
        public ActiveNodeState(List<INodeJob> jobs)
        {
            var token = new CancellationToken();
            jobs.ForEach(job => job.StartAsync(token));
        }

        public override NodeActivationState Deactivate(List<INodeJob> jobs)
        {
            return new DeactiveNodeState(jobs);
        }
    }
}
