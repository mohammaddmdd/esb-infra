using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels
{
    public class ExceptionMessage
    {
        [JsonProperty("exceptions")]
        public object Exceptions { get; set; }
    }
}
