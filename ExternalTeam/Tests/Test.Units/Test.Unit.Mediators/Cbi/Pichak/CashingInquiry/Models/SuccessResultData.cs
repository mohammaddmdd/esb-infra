using Mediator.Pichak.CashingInquiry;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Models
{
    public class SuccessResultData
    {
        [JsonProperty("resultCashing")]
        public bool ResultCashing { get; set; }

        [JsonProperty("conflictList")]
        public List<Conflict> ConflictList { get; set; }
    }
}
