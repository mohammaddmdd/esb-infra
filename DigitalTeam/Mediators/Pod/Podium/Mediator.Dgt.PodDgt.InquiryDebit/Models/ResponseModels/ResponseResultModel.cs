using Newtonsoft.Json;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("header")]
        public ResponseHeader Header { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }
}
