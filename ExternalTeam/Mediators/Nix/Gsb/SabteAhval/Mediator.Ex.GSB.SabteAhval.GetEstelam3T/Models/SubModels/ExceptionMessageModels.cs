using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class ExceptionMessage
    {
        [JsonProperty("exceptions")]
        public object Exceptions { get; set; }
    }
}
