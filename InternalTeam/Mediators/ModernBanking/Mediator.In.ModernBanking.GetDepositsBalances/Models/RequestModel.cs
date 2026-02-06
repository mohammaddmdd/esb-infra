using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetDepositsBalances.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> DepositNumbers { get; set; }
    }
}
