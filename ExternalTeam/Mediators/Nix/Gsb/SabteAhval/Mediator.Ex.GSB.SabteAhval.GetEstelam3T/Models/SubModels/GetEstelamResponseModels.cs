using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class GetEstelamResponse
    {
        [JsonProperty("return")]
        public Return Return { get; set; }
    }
}
