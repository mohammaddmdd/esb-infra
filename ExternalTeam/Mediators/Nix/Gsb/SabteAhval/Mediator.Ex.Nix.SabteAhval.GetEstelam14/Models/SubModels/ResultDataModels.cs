using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;
public interface IResultData { }

public class SuccessResultData: IResultData
{
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string ZipCode { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string Address { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public object Exceptions { get; set; }

    public string TraceId { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public TrackingInfoResult TrackingInfo { get; set; }

    public static SuccessResultData Set(Return response, object exception = null, string traceId=null)
    {
        if (response is null && string.IsNullOrWhiteSpace(traceId)) return null;

        return new SuccessResultData
        {
            Address = response?.Address,
            ZipCode = response?.ZipCode,            
            Exceptions = exception,
            TraceId = traceId,
            TrackingInfo = TrackingInfoResult.Create(response?.TrackingInfo)
        };
    }
}
public class UnsuccessResultData: IResultData
{
    public string TraceId { get; set; }

    public static UnsuccessResultData Set(string traceId = null)
    {
        if (string.IsNullOrWhiteSpace(traceId)) return null;

        return new UnsuccessResultData
        {
            TraceId = traceId
        };
    }
}

