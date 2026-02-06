using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.GrantPermitLoanAndCommitments.Models
{
    public class ResponseModel
    {

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }

    public class Data
    {
        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("isGrantPermit")]
        public string IsGrantPermit { get; set; }

        [JsonProperty("persianCalculationDate")]
        public string PersianCalculationDate { get; set; }

        [JsonProperty("rejectMessages")]
        public List<string> RejectMessages { get; set; }
    }
}
