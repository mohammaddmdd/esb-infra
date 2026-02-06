using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels
{
    public class ResponseInvoiceCheque
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("issuer")]
        public ResponseUser Issuer { get; set; }

        [JsonProperty("caller")]
        public ResponseUser Caller { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("invoice")]
        public ResponseInvoice Invoice { get; set; }

        [JsonProperty("cheque")]
        public ResponseCheque Cheque { get; set; }
    }
}