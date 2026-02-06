using Newtonsoft.Json;

namespace Mediator.In.Insurance.TaahodSarneshin.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public object[] Validations { get; set; }

        [JsonProperty("mablaghTaahod")]
        public double MablaghTaahod { get; set; }

        [JsonProperty("vahedPooli")]
        public string VahedPooli { get; set; }
    }
}
