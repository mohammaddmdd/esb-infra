using Newtonsoft.Json;

namespace Mediator.Proxy.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public InquirySpecialByNationalCodeResult ResultData { get; set; }
    }

    public class NixResponse
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NixResultData ResultData { get; set; }
    }
}
