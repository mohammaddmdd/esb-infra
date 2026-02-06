using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("issueNumber")]
        public long? IssueNumber { get; set; }

        [JsonProperty("values")]
        public List<ResponseStreamType> Values { get; set; }
    }
}