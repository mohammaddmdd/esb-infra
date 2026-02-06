using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResponseModels
{
    internal class ResponseInnerResponse
    {
        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("withDraw")]
        public bool? WithDraw { get; set; }

        //[JsonProperty("issuer")]
        //public ResponseIssuer Issuer{ get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("podMidAccount")]
        public string PodMidAccount { get; set; }

        [JsonProperty("accountInfoSrv")]
        public ResponseAccountInfo AccountInfo { get; set; }

        [JsonProperty("accountPaymentIdType")]
        public string AccountPaymentIdType { get; set; }
        
        [JsonProperty("identifier")]
        public string Identifier { get; set; }

    }
}


