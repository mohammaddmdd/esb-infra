using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit.Analytics;

public record RequestDetailDto
{
    public string RequestKey { get; set; }
    public RequestType RequestType { get; set; }
    public int TotalProcessedRequestCount { get; set; }
    public int ProcessingRequestCount { get; set; }
    public ConcurrentStack<bool> ProcessingRequestCountStack { get; set; }
}