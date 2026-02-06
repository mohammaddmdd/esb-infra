using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels
{
    internal class ResponseResult
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }
        
    }
}
