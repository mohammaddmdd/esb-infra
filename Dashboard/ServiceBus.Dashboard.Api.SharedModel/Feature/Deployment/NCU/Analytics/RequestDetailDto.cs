namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Analytics;

public record RequestDetailDto
{
    public string RequestKey { get; set; }
    public RequestType RequestType { get; set; }
    public int TotalProcessedRequestCount { get; set; }
    public int ProcessingRequestCount { get; set; }
}