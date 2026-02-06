using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishPaymentNumber.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("tpn")]
        public string Tpn { get; set; }
        
        [JsonProperty("state")]
        public string State { get; set; }
        
        [JsonProperty("clientName")]
        public string CLientName { get; set; }

        [JsonProperty("taxAmount")]
        public string TaxAmount { get; set; }

        [JsonProperty("draftId")]
        public string DraftId { get; set; }

        [JsonProperty("enClientName")]
        public string EnClientName { get; set; }

    }
}
