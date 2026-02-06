using Newtonsoft.Json;

namespace Mediator.Pol.CalculateFeeAmount.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public double Amount { get; set; }

        public string CustomerNumber { get; set; }
    }
}
