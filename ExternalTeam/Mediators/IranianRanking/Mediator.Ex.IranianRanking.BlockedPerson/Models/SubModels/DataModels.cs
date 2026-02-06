using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.BlockedPerson.Models.SubModels
{
    public class DataResponse
    {
       // [JsonProperty("organizationPersianName")]
        public string OrganizationPersianName { get; set; }

      //  [JsonProperty("personType")]
        public string PersonType { get; set; }

       // [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

       // [JsonProperty("fullName")]
        public string FullName { get; set; }

      //  [JsonProperty("blockedDateShamsi")]
        public string BlockedDateShamsi { get; set; }
    }
}
