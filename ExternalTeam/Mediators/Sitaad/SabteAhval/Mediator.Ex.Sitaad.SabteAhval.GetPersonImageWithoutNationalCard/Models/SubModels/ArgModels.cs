using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels
{
    public class Arg4OutputRequest
    {
        [JsonProperty("nin")]
        public string Nin { get; set; }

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

        //[JsonProperty("familyHasPostfix")]
        //public string FamilyHasPostfix { get; set; }

        [JsonProperty("shenasnameIssuedate")]
        public string ShenasnameIssueDate { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("cardSeriSerial")]
        public string CardSeriSerial { get; set; }

        [JsonProperty("officeCode")]
        public string OfficeCode { get; set; }

        public static Arg4OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new Arg4OutputRequest
            {
                Nin = !string.IsNullOrWhiteSpace(inputRequest.Nin) ? inputRequest.Nin : string.Empty,
                ShenasnameSeri = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSeri) ? inputRequest.ShenasnameSeri : string.Empty,
                ShenasnameSerial = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSerial) ? inputRequest.ShenasnameSerial : string.Empty,
                BirthDate = !string.IsNullOrWhiteSpace(inputRequest.BirthDate) ? inputRequest.BirthDate : string.Empty,
                CardSeriSerial = !string.IsNullOrWhiteSpace(inputRequest.CardSeriSerial) ? inputRequest.CardSeriSerial : string.Empty,
                Family = !string.IsNullOrWhiteSpace(inputRequest.Family) ? inputRequest.Family : string.Empty,
                FatherName = !string.IsNullOrWhiteSpace(inputRequest.FatherName) ? inputRequest.FatherName : string.Empty,
                Gender = !string.IsNullOrWhiteSpace(inputRequest.Gender) ? inputRequest.Gender : string.Empty,
                Name = !string.IsNullOrWhiteSpace(inputRequest.Name) ? inputRequest.Name : string.Empty,
                OfficeCode = !string.IsNullOrWhiteSpace(inputRequest.OfficeCode) ? inputRequest.OfficeCode : string.Empty,
                ShenasnameIssueDate = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameIssueDate) ? inputRequest.ShenasnameIssueDate : string.Empty,
                ShenasnameNo = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameNo) ? inputRequest.ShenasnameNo : string.Empty
            };
        }
    }
}
