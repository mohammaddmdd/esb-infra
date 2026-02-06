using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses
{
    public class FailedValidationResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
