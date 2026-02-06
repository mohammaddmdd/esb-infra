using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels
{
    public class Data
    {
        [JsonProperty("ResultValue")]
        public bool? ResultValue { get; set; }

        [JsonProperty("ErrorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }
    }
}
