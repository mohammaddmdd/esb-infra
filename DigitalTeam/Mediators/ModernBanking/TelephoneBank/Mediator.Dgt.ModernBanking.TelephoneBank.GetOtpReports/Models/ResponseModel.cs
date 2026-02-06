using Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models
{
    internal class Response
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public ResponseOtpReportsData Data { get; set; }
    }
}