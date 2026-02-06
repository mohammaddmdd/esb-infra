using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models
{
    public class ResponseTest
    {
        [JsonProperty("status")]
        public int? Status { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
    }
    public class SuccessResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public SuccessResultResponseTest Result { get; set; }
    }
    public class UnsuccessResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public List<UnsuccessResultResponseTest> Result { get; set; }
    }
}
