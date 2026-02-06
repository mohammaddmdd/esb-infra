using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels
{
    public class ResponseLastBillImage
    {
        [JsonProperty("bill_identifier")]
        public long? BillIdentifier { get; set; }

        [JsonProperty("payment_identifier")]
        public long? PaymentIdentifier { get; set; }

        [JsonProperty("ext")]
        public string Ext { get; set; }

        [JsonProperty("payment_dead_line")]
        public DateTime? PaymentDeadLine { get; set; }

        [JsonProperty("document")]
        public string Document { get; set; } //base64

        [JsonProperty("company_name")]
        public string CompanyName { get; set; }
    }
}
