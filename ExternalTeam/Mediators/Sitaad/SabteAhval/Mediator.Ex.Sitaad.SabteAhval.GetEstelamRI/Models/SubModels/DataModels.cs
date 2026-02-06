using Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models.SubModels
{
    public class Data
    {
        [JsonProperty("getEstelamRIResponse")]
        public GetEstelamRiResponseData GetEstelamRiResponse { get; set; }
    }
}
