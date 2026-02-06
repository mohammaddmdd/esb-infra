using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Core.LoyalScoreHistory.Models
{
    public class ResponseModel
    {
        [JsonProperty("StatusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("StatusMessage")]
        public string StatusMessage { get; set; }

        [JsonProperty("Errors")]
        public List<string> Errors { get; set; }

        [JsonProperty("Result")]
        public List<Response> Result { get; set; }
    }

    public class Response
    {
       public string CustomerNumber { get; set; }
        public string Date { get; set; }  
        public string Period { get; set; }
        public string Score { get; set; }
        public string Description { get; set; }
        public string ScoreType { get; set; }
        public int TotalCount { get; set; }

    }
}
