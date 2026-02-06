using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models.SubModels
{
    public class GetImageResponse
    {
        [JsonProperty("return")]
        public Return Return { get; set; }
    }
}
