using Newtonsoft.Json;

namespace Mediator.Ex.Stamp.BuyStamp.Models.SubModels
{
    public class ErrorMessage
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }
    }
}
