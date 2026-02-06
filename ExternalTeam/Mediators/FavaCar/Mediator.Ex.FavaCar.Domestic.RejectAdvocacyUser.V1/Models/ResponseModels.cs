using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1.Models.SubModels;

namespace Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1.Models
{
    public class Response
    {
        //[JsonProperty("result")]
        //public string Result { get; set; }

        // [JsonProperty("targetUrl")]
        // public string TargetUrl { get; set; }

        [JsonProperty("result")]
        public bool? Result { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("error")]
        public Error Error { get; set; }

        //[JsonProperty("unAuthorizedRequest")]
        //public bool? UnAuthorizedRequest { get; set; }

        //[JsonProperty("__abp")]
        //public bool? __Abp { get; set; }
    }
}
