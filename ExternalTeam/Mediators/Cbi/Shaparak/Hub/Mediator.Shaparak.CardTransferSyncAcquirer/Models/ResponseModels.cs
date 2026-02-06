using Mediator.Shaparak.CardTransferSyncAcquirer.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Shaparak.CardTransferSyncAcquirer.Models
{
    public class Response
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

        [JsonProperty("securityFactor")]
        public string SecurityFactor { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("errors")]
        public List<ShaparakError> Errors { get; set; }
    }
}
