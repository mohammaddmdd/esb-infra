using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels
{
    public class ResponseCustomerJob
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("jobId")]
        public string JobId { get; set; }

        [JsonProperty("jobDescription")]
        public string JobDescription { get; set; }

    }
}
