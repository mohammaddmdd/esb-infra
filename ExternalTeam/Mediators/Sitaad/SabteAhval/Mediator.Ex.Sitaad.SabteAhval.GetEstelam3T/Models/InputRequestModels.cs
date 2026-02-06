using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models
{
    public class InputRequest
    {                               
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(10:10)")]
        public string Nin { get; set; }

        public string Name { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string ShenasnameSeri { get; set; }

        public string ShenasnameNo { get; set; }

        public string ShenasnameSerial { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string BirthDate { get; set; }

        public string Gender { get; set; }

        public string OfficeCode { get; set; }

        public string BookNo { get; set; }

        public string BookRow { get; set; }

        public int? NameHasPerfix { get; set; }

        public int? NameHasPostfix { get; set; }

        public int? FamilyHasPerfix { get; set; }

        public int? FamilyHasPostfix { get; set; }

        public string DateHasPostfix { get; set; }

        public int? DeathStatus { get; set; }

        public string CardSerial { get; set; }

        public string ShenasnameIssueDate { get; set; }        
    }
}
