using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class Data
    {
        [JsonProperty("error_code")] 
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
        
        [JsonProperty("data_count")]
        public long? DataCount { get; set; }
        
        [JsonProperty("data")]
        public List<InnerData> InnerData { get; set; }
    }
}
