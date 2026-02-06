using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels
{
    public class Data
    {
        [JsonProperty("getEstelam4Response")]
        public GetEstelam GetEstelam4Response { get; set; }
        
        [JsonProperty("Fault")]
        public Fault Fault { get; set; }

    }
}
