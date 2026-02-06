using Mediator.Ex.Chakad.CustomerInquiryStatus.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.CustomerInquiryStatus.Models
{
    public class Response
    {
        [JsonProperty("activationStatus")]
        public List<ActivationStatusResponse> ActivationStatus { get; set; }        
    }

    public class BaseUnsuccessResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class UnsuccessResponse : BaseUnsuccessResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class UnsuccessValidationResponse : BaseUnsuccessResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string,string> ErrorMessage { get; set; }
    }
}
