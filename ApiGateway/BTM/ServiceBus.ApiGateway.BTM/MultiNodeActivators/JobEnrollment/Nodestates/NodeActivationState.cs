using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment.Nodestates
{
    public abstract class NodeActivationState
    {
        public virtual NodeActivationState Activate(List<INodeJob> jobs)
        { return this; }

        public virtual NodeActivationState Deactivate(List<INodeJob> jobs)
        { return this; }
    }
}
