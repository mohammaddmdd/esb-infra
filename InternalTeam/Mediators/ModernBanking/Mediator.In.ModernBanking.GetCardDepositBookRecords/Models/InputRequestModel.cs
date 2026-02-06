using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.GetCardDepositBookRecords.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int SubSystem { get; set; }

        public string Type { get; set; }

        public bool? IsSource { get; set; }

        public string RequestId { get; set; }
    }
}

