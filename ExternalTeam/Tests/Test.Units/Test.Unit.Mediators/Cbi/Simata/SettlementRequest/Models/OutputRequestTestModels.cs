using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models
{
    internal class OutputRequestTest
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("ownerSanaCode")]
        public string OwnerSanaCode { get; set; }

        [JsonProperty("settlementAmount")]
        public long? SettlementAmount { get; set; }
        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;
            return new OutputRequestTest
            {
                OwnerNN = inputRequest.OwnerNN,
                OwnerSanaCode = inputRequest.OwnerSanaCode,
                PromissoryId = inputRequest.PromissoryId,
                SettlementAmount = inputRequest.SettlementAmount,
            };
        }
    }
}
