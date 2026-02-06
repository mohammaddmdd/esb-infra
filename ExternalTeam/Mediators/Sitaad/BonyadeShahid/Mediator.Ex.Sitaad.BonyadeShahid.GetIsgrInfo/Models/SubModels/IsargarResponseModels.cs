using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels
{
    public class IsargarResponse
    {
        [JsonProperty("GetIsgrInfoResult")]
        public IsargarResult IsargarResult { get; set; }
    }
}
