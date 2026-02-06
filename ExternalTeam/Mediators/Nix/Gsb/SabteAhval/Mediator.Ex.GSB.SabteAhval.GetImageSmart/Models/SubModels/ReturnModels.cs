using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels
{
    public class Return
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("exceptionMessage")]
        public string ExceptionMessage { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
