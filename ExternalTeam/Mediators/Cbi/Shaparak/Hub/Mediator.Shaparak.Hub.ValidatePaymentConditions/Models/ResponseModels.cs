using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class Response
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("registrationDate")]
        public long? RegistrationDate { get; set; }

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
