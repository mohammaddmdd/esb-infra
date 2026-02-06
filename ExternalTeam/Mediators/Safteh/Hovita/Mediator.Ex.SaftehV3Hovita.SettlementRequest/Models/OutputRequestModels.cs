using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.SettlementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("settlementAmount")]
        public long? SettlementAmount { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                OwnerNN = inputRequest.OwnerNN,
                PromissoryId = inputRequest.PromissoryId,
                SettlementAmount = inputRequest.SettlementAmount
            };
        }
    }
}
