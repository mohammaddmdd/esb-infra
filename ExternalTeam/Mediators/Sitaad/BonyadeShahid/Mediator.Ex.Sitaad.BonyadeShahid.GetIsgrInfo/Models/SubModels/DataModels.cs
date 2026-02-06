using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels
{
    public class Data
    {
        [JsonProperty("GetIsgrInfoResponse")]
        public IsargarResponse IsargarResponse { get; set; }
    }
}
