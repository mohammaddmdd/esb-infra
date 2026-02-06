using Newtonsoft.Json;
using Mediator.Ex.FavaCar.DeleteAdvocayUserFromBank.Models.SubModels;

namespace Mediator.Ex.FavaCar.DeleteAdvocayUserFromBank.Models
{
    public class Response
    {
        //[JsonProperty("result")]
        //public string Result { get; set; }

        // [JsonProperty("targetUrl")]
        // public string TargetUrl { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("error")]
        public Error Error { get; set; }

        //[JsonProperty("unAuthorizedRequest")]
        //public bool? UnAuthorizedRequest { get; set; }

        //[JsonProperty("__abp")]
        //public bool? Abp { get; set; }
    }
}
