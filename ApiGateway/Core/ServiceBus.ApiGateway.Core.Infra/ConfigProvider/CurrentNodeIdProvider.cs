namespace ServiceBus.ApiGateway.Core.Infra.ConfigProvider
{
    public class CurrentNodeIdProvider
    {
        public string CurrentNodeId { get; private set; }
        public CurrentNodeIdProvider(string nodeId)
        {
            CurrentNodeId = nodeId;
        }
    }

}
