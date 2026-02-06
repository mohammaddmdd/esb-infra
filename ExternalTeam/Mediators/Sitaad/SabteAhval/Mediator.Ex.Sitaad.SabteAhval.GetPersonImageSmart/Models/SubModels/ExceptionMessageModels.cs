using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels
{
    public class ExceptionMessage
    {
        [JsonProperty("exceptions")]
        public object Exceptions { get; set; }
    }
}
