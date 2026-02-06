using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels
{
    public class ResponseCheque
    {
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("maturityDate")]
        public long? MaturityDate { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("chequeType")]
        public string ChequeType { get; set; }

        [JsonProperty("issuer")]
        public ResponseUser Issuer { get; set; }

        [JsonProperty("sayadId")]
        public string SayadId { get; set; }
    }
}