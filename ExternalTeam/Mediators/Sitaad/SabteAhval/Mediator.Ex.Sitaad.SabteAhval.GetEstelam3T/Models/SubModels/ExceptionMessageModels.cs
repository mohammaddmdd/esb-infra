using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class ExceptionMessage
    {
        [JsonProperty("exceptions")]
        public object Exceptions { get; set; }
    }
}
