using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class Data
    {
        [JsonProperty("PersianName")]
        public string PersianName { get; set; }
        
        [JsonProperty("CountryId")]
        public long? CountryId { get; set; }
        
        [JsonProperty("TypeId")]
        public long? TypeId { get; set; }
        
        [JsonProperty("Address")]
        public string Address { get; set; }
        
        [JsonProperty("PostalCode")]
        public string PostalCode { get; set; }
        
        [JsonProperty("ActivityStatus")]
        public bool? ActivityStatus { get; set; }
        
        [JsonProperty("Country")]
        public CountryResponse Country { get; set; }
        
        [JsonProperty("Type")]
        public TypeResponse Type { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
