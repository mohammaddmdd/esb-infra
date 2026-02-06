
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels
{
    public class GetImageSmartResponse
    {
        [JsonProperty("return")]
        public Return Return { get; set; }

    }
}
