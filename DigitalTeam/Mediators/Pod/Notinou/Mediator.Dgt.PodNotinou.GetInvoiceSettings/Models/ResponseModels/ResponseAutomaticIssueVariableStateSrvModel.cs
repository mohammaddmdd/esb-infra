using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseAutomaticIssueVariableStateSrv
    {
        [JsonProperty("excess")]
        public List<ResponseExcess> Excess { get; set; }

        [JsonProperty("match")]
        public bool? Match { get; set; }

        [JsonProperty("required")]
        public List<ResponseRequired> Required { get; set; }

        [JsonProperty("warning")]
        public bool? Warning { get; set; }
    }
}
