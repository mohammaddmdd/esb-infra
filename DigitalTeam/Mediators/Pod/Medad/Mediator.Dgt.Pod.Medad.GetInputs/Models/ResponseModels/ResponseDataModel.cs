

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetInputs.Models.ResponseModels;

public class ResponseData
{
    [JsonProperty("inputs")]
    public List<string> Inputs { get; set; }
}
