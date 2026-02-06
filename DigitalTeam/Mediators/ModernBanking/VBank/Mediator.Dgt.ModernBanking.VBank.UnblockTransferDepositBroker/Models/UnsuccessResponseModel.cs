using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.VBank.UnblockTransferDepositBroker.Models
{
    public class UnsuccessResponse 
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}