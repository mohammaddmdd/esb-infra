using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.InquiryAttorneryDeposit.Models
{
    public class SuccessResponseModel
    {
        public bool exists { get; set; }
    }
    public class UnsuccessResponseModel
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}