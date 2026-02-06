
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResponseDataResult
    {
        [JsonProperty("data")]
        public string Data { get; set; }

        [JsonProperty("iat")]
        public string Iat { get; set; }
    }
}
