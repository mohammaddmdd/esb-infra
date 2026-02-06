using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.Inquiry.Models.SubModels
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

        internal static SettlementResult Create(SettlementResponse settlements)
        {
            if (settlements is null) return null;

            return new SettlementResult
            {
                SettlementAmount = settlements.SettlementAmount,
                SettlementType = settlements.SettlementType,
                CreationDate = settlements.CreationDate,
                CreationTime = settlements.CreationTime,
                Number = settlements.Number                
            };
        }
    }
}
