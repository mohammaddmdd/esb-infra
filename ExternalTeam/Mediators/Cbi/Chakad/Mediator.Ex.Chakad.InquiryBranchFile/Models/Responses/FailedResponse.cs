using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses
{
    public class FailedResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
}
