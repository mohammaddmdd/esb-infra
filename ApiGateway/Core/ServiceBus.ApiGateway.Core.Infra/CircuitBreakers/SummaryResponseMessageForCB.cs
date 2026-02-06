namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public class SummaryResponseMessageForCB
    {
        public int HttpStatusCode { get; set; }
        public bool IsSuccessStatusCode { get; set; }
        public string Content { get; set; }
        public string ReqId { get; set; }
        public string EndpointUri { get; set; }
    }
}

