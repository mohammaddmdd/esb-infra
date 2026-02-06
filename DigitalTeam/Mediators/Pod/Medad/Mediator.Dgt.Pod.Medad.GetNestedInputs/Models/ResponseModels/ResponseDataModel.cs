using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetNestedInputs.Models.ResponseModels
{
    internal class ResponseData
    {
        [JsonProperty("inputs")]
        public object Inputs { get; set; }
    }
}
