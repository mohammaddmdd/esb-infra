using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.SettlementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("draftId")]
        public string DraftId { get; set; }

        [JsonProperty("ownerNN")]
        public string OwnerNationalNumber { get; set; }

        [JsonProperty("settlementAmount")]
        public string SettlementAmount { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                DraftId = inputRequest.DraftId,
                SettlementAmount = inputRequest.SettlementAmount,
                OwnerNationalNumber = inputRequest.OwnerNationalNumber,             
            };
        }
    }
}
