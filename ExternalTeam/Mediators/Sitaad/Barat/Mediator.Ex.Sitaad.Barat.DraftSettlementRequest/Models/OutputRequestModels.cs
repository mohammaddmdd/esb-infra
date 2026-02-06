
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("settlementAmount")]
        public long? SettlementAmount { get; set; }

        [JsonProperty("draftId")]
        public long DraftId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                OwnerNN = input.OwnerNN,
                SettlementAmount = input.SettlementAmount,
                DraftId = input.DraftId
            };
        }
    }
}
