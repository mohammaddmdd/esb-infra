using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishRequestCancel.Models.SubModels
{
    public class Info
    {
        [JsonProperty("isSuccessfullyInformed")]
        public bool? IsSuccessfullyInformed { get; set; }
    }   
}
