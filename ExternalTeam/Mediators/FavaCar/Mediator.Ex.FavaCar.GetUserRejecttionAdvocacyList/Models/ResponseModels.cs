using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models.SubModels;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public List<UserRejectionAdvocacyResponse> Result { get; set; }

        //[JsonProperty("targetUrl")]
        //public object TargetUrl { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("error")]
        public ErrorResponse Error { get; set; }

        //[JsonProperty("unAuthorizedRequest")]
        //public bool? UnAuthorizedRequest { get; set; }

        //[JsonProperty("__abp")]
        //public bool? Abp { get; set; }
    }
}
