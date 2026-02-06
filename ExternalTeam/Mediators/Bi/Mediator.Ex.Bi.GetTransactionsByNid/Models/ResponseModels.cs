using Mediator.Ex.Bi.GetTransactionsByNid.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Models
{
    public class Response
    {
        [JsonProperty("TotalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("Report")]
        public List<ReportResponse> ResponseReport { get; set; }
    }    
}
