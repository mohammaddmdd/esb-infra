namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query.FilterModels
{
    public class AsyncRequestFilter
    {
        public string TrackerId { get; set; }
        public bool BypassTrxDate { get; set; } = false;
    }
}
