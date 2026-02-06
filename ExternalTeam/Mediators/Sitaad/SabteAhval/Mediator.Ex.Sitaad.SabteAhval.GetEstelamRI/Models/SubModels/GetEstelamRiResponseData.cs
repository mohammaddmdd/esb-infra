using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class GetEstelamRiResponseData
    {
        [JsonProperty("return")]
        public GetEstelamRiReturn Return { get; set; }
    }
}
