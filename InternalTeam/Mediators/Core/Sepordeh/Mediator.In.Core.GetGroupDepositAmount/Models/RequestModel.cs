using Newtonsoft.Json;

namespace Mediator.In.Core.GetGroupDepositAmount.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> DepositNumbers { get; set; }
    }
}
