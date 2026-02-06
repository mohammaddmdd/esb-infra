using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models.SubModels
{
    public class SuccessResult
    {
        [JsonProperty("trace")]
        public long? Trace { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("remain")]
        public RemainResponse Remain { get; set; }

        [JsonProperty("history")]
        public List<HistoryResponse> HistoryList { get; set; }
    }

    public class UnSuccessResult
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Desc { get; set; }
    }
}
