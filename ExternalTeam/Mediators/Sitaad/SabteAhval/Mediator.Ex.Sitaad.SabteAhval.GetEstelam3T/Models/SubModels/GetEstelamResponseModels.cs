using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class GetEstelamResponse
    {
        [JsonProperty("return")]
        public Return Return { get; set; }
    }
}
