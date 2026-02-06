using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

public class Return
{
    [JsonProperty("zipCode")]
    public string ZipCode { get; set; }

    [JsonProperty("address")]
    public string Address { get; set; }

    [JsonProperty("trackingInfo")]
    public TrackingInfoResponse TrackingInfo { get; set; }

    [JsonProperty("serviceStatus")]
    public List<ServiceStatus> ServiceStatus { get; set; }

    [JsonProperty("messageList")]
    public List<string> MessageList { get; set; }

    [JsonProperty("errorMessageList")]
    public List<string> ErrorMessageList { get; set; }
}
