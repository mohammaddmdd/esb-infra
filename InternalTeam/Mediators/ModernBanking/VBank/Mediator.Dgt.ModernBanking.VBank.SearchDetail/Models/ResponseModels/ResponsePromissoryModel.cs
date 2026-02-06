using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetail.Models.ResponseModels
{
    public class ResponsePromissory
    {
        [JsonProperty("requirement")]
        public ResponsePromissoryRequirement Requirement { get; set; }

        [JsonProperty("value")]
        public ResponsePromissoryValue Value { get; set; }
    }
}
