using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels
{
    public class Data
    {
        [JsonProperty("getImageSmartResponse")]
        public GetImageSmartResponse GetImageSmartResponse { get; set; }

        [JsonProperty("Fault")]
        public Fault Fault { get; set; }
    }
}
