using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("settlementAmount")]
        public long SettlementAmount { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                OwnerNN = input.OwnerNN,
                SettlementAmount = input.SettlementAmount,
                PromissoryId = input.PromissoryId
            };
        }
    }
}