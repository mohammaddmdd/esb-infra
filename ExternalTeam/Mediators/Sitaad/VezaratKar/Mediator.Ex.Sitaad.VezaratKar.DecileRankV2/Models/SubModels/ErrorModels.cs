using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models.SubModels
{
    public class Error
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
}
