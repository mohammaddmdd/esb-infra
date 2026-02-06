using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetLegalPerson.Models.SubModels
{
    public class Data
    {
        [JsonProperty("PersianName")]
        public string PersianName { get; set; }
        
        [JsonProperty("LatinName")]
        public string LatinName { get; set; }
        
        [JsonProperty("ShortName")]
        public string ShortName { get; set; }
        
        [JsonProperty("RegisterNumber")]
        public string RegisterNumber { get; set; }

        [JsonProperty("RegisterDate")]
        public string RegisterDate { get; set; }

        [JsonProperty("OrganizationType")]
        public string OrganizationType { get; set; }
        
        [JsonProperty("OwnerType")]
        public string OwnerType { get; set; }
        
        [JsonProperty("ActivityType")]
        public string ActivityType { get; set; }
                
        [JsonProperty("RegistrationCountry")]
        public RegistrationCountryResponse RegistrationCountry { get; set; }
                
        [JsonProperty("ContactInformation")]
        public ContactInformationResponse ContactInformation { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatuses { get; set; }
    }
}
