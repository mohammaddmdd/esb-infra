using Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResponseResultData ResultData { get; set; }
    }
}
