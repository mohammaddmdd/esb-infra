using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.GetCenterService.Models.SubModels
{
    public class Data
    {
        [JsonProperty("serviceId")]
        public string ServiceId { get; set; }

        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }
    }
}
