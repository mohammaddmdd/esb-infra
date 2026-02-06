using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.InsuranceCompany.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }

        [JsonProperty("sherkatBimehID")]
        public int InsuranceCompanyCode { get; set; }

        [JsonProperty("naam")]
        public string InsuranceCompanyName { get; set; }

        [JsonProperty("centInsurCode")]
        public int? CentralInsuranceCode { get; set; }

    }
    public class Validation
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("errMsgKey")]
        public string ErrMsgKey { get; set; }

        [JsonProperty("parameters")]
        public string[] Parameters { get; set; }

        [JsonProperty("warning")]
        public bool Warning { get; set; }
    }
}
