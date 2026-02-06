using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models.SubModels
{
    public class Data
    {
        [JsonProperty("getImage6Response")]
        public GetImageResponse GetImageResponse { get; set; }

        [JsonProperty("Fault")]
        public Fault Fault { get; set; }
    }
}
