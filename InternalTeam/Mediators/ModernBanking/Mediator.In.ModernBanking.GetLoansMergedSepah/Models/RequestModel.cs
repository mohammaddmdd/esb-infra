using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetLoansMergedSepah.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int BankCode { get; set; }
    }
}
