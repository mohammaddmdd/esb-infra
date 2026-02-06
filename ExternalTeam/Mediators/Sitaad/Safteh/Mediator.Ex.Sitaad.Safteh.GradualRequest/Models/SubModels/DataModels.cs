using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GradualRequest.Models.SubModels
{
    public class Data
    {
        [JsonProperty("result")]
        public InnerResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
    public class InnerResponseResult
    {
        [JsonProperty("data")]
        public InnerData InnerData { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
    public class InnerData
    {
        [JsonProperty("resCode")]
        public long? ResponseCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
  
}