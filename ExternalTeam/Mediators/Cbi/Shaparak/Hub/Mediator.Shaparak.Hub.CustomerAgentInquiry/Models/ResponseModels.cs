using Mediator.Shaparak.Hub.CustomerAgentInquiry.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Shaparak.Hub.CustomerAgentInquiry.Models
{
    public class Response
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("status")]
        public byte? Status { get; set; }

        [JsonProperty("registrationDate")]
        public double? RegistrationDate { get; set; }

        [JsonProperty("additionalResponseData")]
        public string AdditionalResponseData { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("approvalCode")]
        public string ApprovalCode { get; set; }

        [JsonProperty("errors")]
        public List<ResponseError> Errors { get; set; }
    }
}
