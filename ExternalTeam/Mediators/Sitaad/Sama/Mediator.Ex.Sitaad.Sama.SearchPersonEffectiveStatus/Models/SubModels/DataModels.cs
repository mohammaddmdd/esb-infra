using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sama.SearchPersonEffectiveStatus.Models.SubModels
{
    public class Data
    {
        [JsonProperty("ResultValue")] 
        public string ResultValue { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }
    }
}
