using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS95.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("result")]
        public bool? Result { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
