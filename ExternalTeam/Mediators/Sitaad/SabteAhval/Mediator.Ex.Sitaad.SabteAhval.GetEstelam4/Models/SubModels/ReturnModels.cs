using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels
{
    public class Return
    {
        [JsonProperty("nin")]
        public string NationalId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("shenasnameSeri")]
        public string ShenasnameSeri { get; set; }

        [JsonProperty("shenasnameNo")]
        public string ShenasnameNo { get; set; }

        [JsonProperty("shenasnameSerial")]
        public string ShenasnameSerial { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("officeCode")]
        public string OfficeCode { get; set; }

        [JsonProperty("officeName")]
        public string OfficeName { get; set; }

        [JsonProperty("bookNo")]
        public string BookNo { get; set; }

        [JsonProperty("bookRow")]
        public List<string> BookRow { get; set; }

        [JsonProperty("deathStatus")]
        public List<string> DeathStatus { get; set; }

        [JsonProperty("deathDate")]
        public string DeathDate { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("exceptionMessage")]
        public string ExceptionMessage { get; set; }

        [JsonProperty("zipcode")]
        public string Zipcode { get; set; }

        [JsonProperty("zipcode_Desc")]
        public string ZipcodeDesc { get; set; }

    }
}
