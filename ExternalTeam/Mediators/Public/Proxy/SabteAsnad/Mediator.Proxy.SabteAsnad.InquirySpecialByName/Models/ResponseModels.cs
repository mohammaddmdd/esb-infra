using Newtonsoft.Json;
using ResultData = Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models.SubModels.ResultData;
using NixResultData = Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models.SubModels.NixResultData;
using Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models.SubModels;

namespace Mediator.Proxy.SabteAsnad.InquirySpecialByName.Models
{
    public class SitaadResponse 
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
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
