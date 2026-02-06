
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.TipKhodro.Models
{

    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        
        [JsonProperty("tipID")]
        public int TypeId { get; set; }
        
        [JsonProperty("tip")]
        public string Type { get; set; }
      
        [JsonProperty("systemID")]
        public int SystemID { get; set; }

        [JsonProperty("brandID")]
        public int BrandID { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; }

        [JsonProperty("noeVasilehID")]
        public int NoeVasilehID { get; set; }

        [JsonProperty("zarfiat")]
        public int Zarfiat { get; set; }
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
