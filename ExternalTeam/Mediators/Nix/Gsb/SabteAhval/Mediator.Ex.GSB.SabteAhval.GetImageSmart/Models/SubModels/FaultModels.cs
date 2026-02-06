using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels
{
    public class Fault
    {
        [JsonProperty("faultcode")]
        public string FaultCode { get; set; }

        [JsonProperty("faultstring")]
        public string Faultstring { get; set; }
    }
}
