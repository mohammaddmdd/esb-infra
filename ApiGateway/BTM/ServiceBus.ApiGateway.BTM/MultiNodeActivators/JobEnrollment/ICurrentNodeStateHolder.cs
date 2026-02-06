using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment.Nodestates;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment
{
    public interface ICurrentNodeStateHolder
    {
        NodeActivationState NodeState { get; }
        string CurrentNodeId { get; }

        bool IsNodeActive();
        void Activate();
        void Deactivate();
        void Register(INodeJob job);

    }
}
