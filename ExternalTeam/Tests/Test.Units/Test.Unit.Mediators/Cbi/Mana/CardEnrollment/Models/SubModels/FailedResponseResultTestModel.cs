using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels
{
    public class FailedResponseResultTest
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("param")]
        public string Param { get; set; }
        [JsonProperty("values")]
        public List<object> Values { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
