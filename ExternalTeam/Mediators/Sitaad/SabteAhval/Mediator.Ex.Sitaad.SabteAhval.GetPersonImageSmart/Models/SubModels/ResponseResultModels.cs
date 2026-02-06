using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class XMLResponseResult
    {
        [JsonProperty("data")]
        public XmlData Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}

