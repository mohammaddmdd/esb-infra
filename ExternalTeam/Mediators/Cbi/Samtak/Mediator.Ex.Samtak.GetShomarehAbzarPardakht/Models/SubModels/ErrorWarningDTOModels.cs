using Newtonsoft.Json;

namespace Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models.SubModels
{
    public class ErrorWarningDTO
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("dsc")]
        public string Dsc { get; set; }

        [JsonProperty("validatedValue")]
        public string ValidatedValue { get; set; }
    }
}
