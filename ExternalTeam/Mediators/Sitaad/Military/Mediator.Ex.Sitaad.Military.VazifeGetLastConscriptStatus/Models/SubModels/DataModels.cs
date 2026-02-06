using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.VazifeGetLastConscriptStatus.Models.SubModels
{
    public class Data
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }
        
        [JsonProperty("expirationDate")]
        public string ExpirationDate { get; set; }
    }
}
