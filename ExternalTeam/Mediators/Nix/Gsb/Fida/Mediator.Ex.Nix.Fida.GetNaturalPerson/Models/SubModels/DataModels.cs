using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels
{
    public class Data
    {
        [JsonProperty("PersianFirstName")]
        public string PersianFirstName { get; set; }
        
        [JsonProperty("PersianLastName")]
        public string PersianLastName { get; set; }
        
        [JsonProperty("PersianFatherName")]
        public string PersianFatherName { get; set; }
        
        [JsonProperty("AncestorName")]
        public string AncestorName { get; set; }
        
        [JsonProperty("BirthDate")]
        public string BirthDate { get; set; }
        
        [JsonProperty("BirthPlaceCountry")]
        public BirthPlaceCountryResponse BirthPlaceCountry { get; set; }
        
        [JsonProperty("CityOfBirth")]
        public string CityOfBirth { get; set; }
        
        [JsonProperty("Nationality")]
        public NationalityResponse Nationality { get; set; }
        
        [JsonProperty("Photo")]
        public string Photo { get; set; }
        
        [JsonProperty("LatinFirstName")]
        public string LatinFirstName { get; set; }
        
        [JsonProperty("LatinLastName")]
        public string LatinLastName { get; set; }
        
        [JsonProperty("LatinFatherName")]
        public string LatinFatherName { get; set; }
        
        [JsonProperty("IdentificationDocument")]
        public IdentificationDocumentResponse IdentificationDocument { get; set; }
        
        [JsonProperty("Gender")]
        public string Gender { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatuses { get; set; }
    }
}
