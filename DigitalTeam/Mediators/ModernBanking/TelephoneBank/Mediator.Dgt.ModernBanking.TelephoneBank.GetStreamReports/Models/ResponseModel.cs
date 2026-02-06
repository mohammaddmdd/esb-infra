using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models
{
    public class Response
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public ResponseData Data { get; set; }
    }
}