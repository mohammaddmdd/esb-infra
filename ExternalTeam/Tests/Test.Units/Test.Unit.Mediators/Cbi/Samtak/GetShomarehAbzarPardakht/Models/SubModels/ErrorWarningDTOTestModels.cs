using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models.SubModels
{
    public class ErrorWarningDTOTest
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("dsc")]
        public string Dsc { get; set; }

        [JsonProperty("validatedValue")]
        public string ValidatedValue { get; set; }
    }
}
