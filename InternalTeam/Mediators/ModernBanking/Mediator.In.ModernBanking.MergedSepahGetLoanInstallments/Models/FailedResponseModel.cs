using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
