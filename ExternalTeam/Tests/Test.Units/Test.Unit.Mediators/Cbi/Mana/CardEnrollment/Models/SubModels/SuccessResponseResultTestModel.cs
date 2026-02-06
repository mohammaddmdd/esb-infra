using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels
{
    public class SuccessResponseResultTest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }
    }
}
