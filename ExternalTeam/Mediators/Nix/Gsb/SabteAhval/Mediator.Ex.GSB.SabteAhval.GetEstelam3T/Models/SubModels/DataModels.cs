using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class Data
    {
        [JsonProperty("getEstelam3TResponse")]
        public GetEstelamResponse GetEstelamResponse { get; set; }

        [JsonProperty("Fault")]
        public Fault Fault { get; set; }
    }
}
