using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.UsageCode.Models
{

    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }

        [JsonProperty("moredEstefadehID")]
        public int MoredEstefadehID { get; set; }

        [JsonProperty("moredEstefadeh")]
        public string MoredEstefadeh { get; set; }

        [JsonProperty("centInsurCode")]
        public string CentInsurCode { get; set; }

        [JsonProperty("noeVasilehList")]
        public List<NoeVasilehList> NoeVasilehList { get; set; }
    }

    public class NoeVasilehList
    {
        [JsonProperty("noeVasilehID")]
        public int NoeVasilehID { get; set; }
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
