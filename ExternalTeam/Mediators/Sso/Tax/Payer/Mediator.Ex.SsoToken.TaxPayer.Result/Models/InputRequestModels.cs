using Mediator.Ex.SsoToken.TaxPayer.Result.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.SsoToken.TaxPayer.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public OauthTokenResultData ResultData { get; set; }

    }
}
