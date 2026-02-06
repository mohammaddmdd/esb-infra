using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public ResponseData Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
