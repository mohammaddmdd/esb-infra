using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models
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

        [JsonProperty("shenasnameSerial")]
        public string ShenasnameSerial { get; set; }

        [JsonProperty("shenasnameNo")]
        public string ShenasnameNo { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("cardSeriSerial")]
        public string CardSeriSerial { get; set; }

        [JsonProperty("officeCode")]
        public string OfficeCode { get; set; }

        [JsonProperty("shenasnameIssueDate")]
        public string ShenasnameIssueDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userName, string password, string keyhanUserId, string keyhanSerialId)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                Arg0 = userName,
                Arg1 = password,
                Arg2 = keyhanUserId,
                Arg3 = keyhanSerialId,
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
