using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Shaparak.TransferConfirmationSyncAcquirer.Models.SubModels;

namespace Mediator.Shaparak.TransferConfirmationSyncAcquirer.Models
{
    public class Response
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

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
