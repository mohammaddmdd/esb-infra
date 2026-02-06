using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels
{
    public class ResponseProfile
    {
        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("businessActivation")]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("conditions")]
        public List<ResponseCondition> Conditions { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("financialActivationState")]
        public string FinancialActivationState { get; set; }
    }
}
