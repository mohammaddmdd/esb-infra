using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models.ResponseModels
{
    internal class ResponseData
    {
        [JsonProperty("issueNumber")]
        public long? IssueNumber { get; set; }

        [JsonProperty("values")]
        public List<ResponseOtpType> OtpTypes { get; set; }
    }
}