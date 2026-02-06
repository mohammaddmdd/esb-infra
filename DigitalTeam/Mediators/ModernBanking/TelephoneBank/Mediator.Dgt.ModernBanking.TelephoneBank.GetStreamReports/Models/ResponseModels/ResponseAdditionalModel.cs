using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels
{
    public class ResponseAdditional
    {
        [JsonProperty("offset")]
        public long? Offset { get; set; }

        [JsonProperty("limit")]
        public long? Limit { get; set; }

        [JsonProperty("lastPage")]
        public long? LastPage { get; set; }

        [JsonProperty("totalItems")]
        public long? TotalItems { get; set; }
    }
}