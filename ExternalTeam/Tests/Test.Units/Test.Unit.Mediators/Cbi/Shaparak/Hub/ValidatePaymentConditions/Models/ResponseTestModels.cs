using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class ResponseTest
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
        public List<ResponseErrorTest> Errors { get; set; }
    }
}
