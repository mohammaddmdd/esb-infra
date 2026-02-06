using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels
{
    public class GetImageResponse
    {
        [JsonProperty("return")]
        public Return Return { get; set; }
    }
}
