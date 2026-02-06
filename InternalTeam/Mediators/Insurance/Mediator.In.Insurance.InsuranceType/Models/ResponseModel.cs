using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.InsuranceType.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }

        [JsonProperty("anvaBimehID")]
        public int AnvaBimehID { get; set; } 
        
        [JsonProperty("noeBimeh")]
        public string NoeBimeh { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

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
