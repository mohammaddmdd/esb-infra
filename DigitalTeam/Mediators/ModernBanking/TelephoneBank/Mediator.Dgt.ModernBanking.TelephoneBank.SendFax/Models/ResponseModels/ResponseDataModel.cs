using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendFax.Models.ResponseModels
{
    internal class ResponseData
    {
        [JsonProperty("issueNumber")]
        public long? IssueNumber { get; set; }
    }
}