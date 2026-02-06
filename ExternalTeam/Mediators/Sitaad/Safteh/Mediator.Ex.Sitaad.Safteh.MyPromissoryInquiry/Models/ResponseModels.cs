using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models
{
    /// <summary>
    /// The reply from the external service, containing status and data.
    /// </summary>
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}