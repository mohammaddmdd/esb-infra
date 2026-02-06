using Newtonsoft.Json;
using Mediator.Ex.Nix.Transport.LicenceInquiry.Models.SubModels;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Models
{
    public class Response
    {        
        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class SuccessResponse : Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }        
    }

    public class FailedResponse : Response
    {        
        [JsonProperty("status")]
        public new long? Status { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("violations")]
        public object Violations { get; set; }
    }
}
