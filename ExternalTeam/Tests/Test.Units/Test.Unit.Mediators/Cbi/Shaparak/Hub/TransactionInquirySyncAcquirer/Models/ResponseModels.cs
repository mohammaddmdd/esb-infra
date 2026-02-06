using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models
{
    public class ResponseTest
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("stan")]
        public string Stan { get; set; }

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("additionalResponseData")]
        public string AdditionalResponseData { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("transactionType")]
        public string TransactionType { get; set; }

        [JsonProperty("securityFactor")]
        public string SecurityFactor { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("errors")]
        public List<ResponseErrorTest> Errors { get; set; }
    }
}
