using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishPaymentNumber.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("tpn")]
        public long? Tpn { get; set; }
        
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

        [JsonProperty("resCode")]
        public string ResCode { get; set; }

        [JsonProperty("oprDescr")]
        public string OprDescr { get; set; }
    }
}
