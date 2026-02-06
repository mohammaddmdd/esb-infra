using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses
{
    public class FailedResponseModel : FailedResponse
    {

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
}
