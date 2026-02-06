namespace ServiceBus.ApiGateway.Business.Endpoint
{
    public struct ApiManagerKey
    {
        public ApiManagerKey(int subscriptionId, string endpointClientType)
        {
            SubscriptionId = subscriptionId;
            EndpointClientType = endpointClientType;
        }

        public int SubscriptionId { get; set; }
        public string EndpointClientType { get; set; }
    }
}