using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

public class Data
{
    [JsonProperty("getEstelam14Response")]
    public GetEstelam GetEstelamResponse { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("exceptionMessage")]
    public string ExceptionMessage { get; set; }

    [JsonProperty("Fault")]
    public Fault Fault { get; set; }
}
