

using Newtonsoft.Json;

namespace Mediator.Ex.Cge.ExportCommitmentInquiry.Models
{
    public class Response
    {
        [JsonProperty("national_id")]
        public string NationalId { get; set; }
        
        [JsonProperty("commitment_percentage")]
        public float? CommitmentPercentage { get; set; }
        
        [JsonProperty("granting_facility_types")]
        public bool? GrantingFacilityTypes { get; set; }
        
        [JsonProperty("commitment_creation")]
        public bool? CommitmentCreation { get; set; }
        
        [JsonProperty("detail")]
        public string Detail { get; set; }

        [JsonProperty("operations_related_to_currency_allocation")]
        public bool? OperationsRelatedToCurrencyAllocation { get; set; }


    }
}
