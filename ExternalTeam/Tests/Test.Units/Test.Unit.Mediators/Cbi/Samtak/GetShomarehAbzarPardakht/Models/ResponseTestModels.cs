using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models
{
    public class ResponseTest
    {
        [JsonProperty("errorList")]
        public List<ErrorWarningDTOTest> ErrorList { get; set; }

        [JsonProperty("warningList")]
        public List<ErrorWarningDTOTest> WarningList { get; set; }

        [JsonProperty("returnContent")]
        public string ReturnContent { get; set; }
    }
}
