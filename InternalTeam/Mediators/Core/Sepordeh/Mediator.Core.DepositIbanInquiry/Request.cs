using Newtonsoft.Json;

namespace Mediator.Core.DepositIbanInquiry
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        public string DestinationIBAN { get; set; }
    }
}
