using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.Country.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public List<object> Validations { get; set; }

        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("centInsurCode")]
        public string CentInsurCode { get; set; }
    }
}
