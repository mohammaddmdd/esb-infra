using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.SettlementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("ownerSanaCode")]
        public string OwnerSanaCode { get; set; }

        [JsonProperty("settlementAmount")]
        public long? SettlementAmount { get; set; }
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;
            return new OutputRequest
            {
                OwnerNN = inputRequest.OwnerNN,
                OwnerSanaCode = inputRequest.OwnerSanaCode,
                PromissoryId = inputRequest.PromissoryId,
                SettlementAmount = inputRequest.SettlementAmount,
            };
        }
    }
}
