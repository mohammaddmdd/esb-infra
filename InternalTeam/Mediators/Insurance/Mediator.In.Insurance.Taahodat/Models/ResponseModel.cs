using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.Taahodat.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public List<object> Validations { get; set; }

        [JsonProperty("mablaghTaahod")]
        public double CommitmentAmount { get; set; }

        [JsonProperty("vahedPooli")]
        public string Currency { get; set; }
    }
}
