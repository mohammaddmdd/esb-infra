using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels
{
    public class SettlementResponse
    {
        [JsonProperty("settlementAmount")]
        public string SettlementAmount { get; set; }

        [JsonProperty("settlementType")]
        public string SettlementType { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
    }

    public class SettlementResult
    {
        public string SettlementAmount { get; set; }

        public string SettlementType { get; set; }

        public string Number { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public static SettlementResult Create(SettlementResponse response)
        {
            if(response is null)
                return null;
            return new SettlementResult
            {
                SettlementAmount = response.SettlementAmount,
                SettlementType = response.SettlementType,
                CreationDate = response.CreationDate,
                CreationTime = response.CreationTime,
                Number = response.Number,
            };
        }
    }
}
