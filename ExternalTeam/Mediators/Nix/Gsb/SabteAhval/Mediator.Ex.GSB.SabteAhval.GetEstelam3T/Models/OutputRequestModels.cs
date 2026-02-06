using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models
{
    public class OutputRequest
    {
        [JsonProperty("arg0")]
        public string Arg0 { get; set; }

        [JsonProperty("arg1")]
        public string Arg1 { get; set; }

        [JsonProperty("arg2")]
        public string Arg2 { get; set; }

        [JsonProperty("arg3")]
        public string Arg3 { get; set; }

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

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("officeCode")]
        public string OfficeCode { get; set; }

        [JsonProperty("bookNo")]
        public string BookNo { get; set; }

        [JsonProperty("bookRow")]
        public string BookRow { get; set; }

        [JsonProperty("nameHasPerfix")]
        public int? NameHasPerfix { get; set; }

        [JsonProperty("nameHasPostfix")]
        public int? NameHasPostfix { get; set; }

        [JsonProperty("familyHasPerfix")]
        public int? FamilyHasPerfix { get; set; }

        [JsonProperty("familyHasPostfix")]
        public int? FamilyHasPostfix { get; set; }

        [JsonProperty("dateHasPostfix")]
        public string DateHasPostfix { get; set; }

        [JsonProperty("deathStatus")]
        public int? DeathStatus { get; set; }

        [JsonProperty("cardSerial")]
        public string CardSerial { get; set; }

        [JsonProperty("shenasnameIssueDate")]
        public string ShenasnameIssueDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userName, string password, string keyhanUserId, string keyhanSerialKey)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                Arg0 = userName,
                Arg1 = password,
                Arg2 = keyhanUserId,
                Arg3 = keyhanSerialKey,
                Nin = inputRequest.Nin,
                BirthDate = inputRequest.BirthDate,
                DeathStatus = inputRequest.DeathStatus,
                NameHasPerfix = inputRequest.NameHasPerfix,
                NameHasPostfix = inputRequest.NameHasPostfix,
                FamilyHasPerfix = inputRequest.FamilyHasPerfix,
                FamilyHasPostfix = inputRequest.FamilyHasPostfix,
                Name = !string.IsNullOrWhiteSpace(inputRequest.Name) ? inputRequest.Name : string.Empty,
                Family = !string.IsNullOrWhiteSpace(inputRequest.Family) ? inputRequest.Family : string.Empty,
                BookNo = !string.IsNullOrWhiteSpace(inputRequest.BookNo) ? inputRequest.BookNo : string.Empty,
                Gender = !string.IsNullOrWhiteSpace(inputRequest.Gender) ? inputRequest.Gender : string.Empty,
                BookRow = !string.IsNullOrWhiteSpace(inputRequest.BookRow) ? inputRequest.BookRow : string.Empty,
                FatherName = !string.IsNullOrWhiteSpace(inputRequest.FatherName) ? inputRequest.FatherName : string.Empty,
                OfficeCode = !string.IsNullOrWhiteSpace(inputRequest.OfficeCode) ? inputRequest.OfficeCode : string.Empty,
                CardSerial = !string.IsNullOrWhiteSpace(inputRequest.CardSerial) ? inputRequest.CardSerial : string.Empty,
                ShenasnameNo = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameNo) ? inputRequest.ShenasnameNo : string.Empty,
                ShenasnameSeri = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSeri) ? inputRequest.ShenasnameSeri : string.Empty,
                DateHasPostfix = !string.IsNullOrWhiteSpace(inputRequest.DateHasPostfix) ? inputRequest.DateHasPostfix : string.Empty,
                ShenasnameSerial = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSerial) ? inputRequest.ShenasnameSerial : string.Empty,
                ShenasnameIssueDate = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameIssueDate) ? inputRequest.ShenasnameIssueDate : string.Empty                
            };
        }
    }
}
