using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels
{
    public class Fault
    {
        [JsonProperty("faultCode")]
        public string FaultCode { get; set; }

        [JsonProperty("faultstring")]
        public string Faultstring { get; set; }
    }
}
