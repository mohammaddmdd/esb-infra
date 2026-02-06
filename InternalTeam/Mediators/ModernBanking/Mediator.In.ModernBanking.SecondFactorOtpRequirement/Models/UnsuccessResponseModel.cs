using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SecondFactorOtpRequirement.Models
{
    public class UnsuccessResponseModel
    {
        [JsonProperty("validations")]
        public Validations Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class Validations
    {
        [JsonProperty("input.SrcDeposit")]
        public List<string> SourceDepositNumber { get; set; }

        [JsonProperty("input.DestDeposit")]
        public List<string> DestDepositNumber { get; set; }

        [JsonProperty("input.Amount")]
        public List<string> Amount { get; set; }

        [JsonProperty("input.TrxType")]
        public List<string> TransactionType { get; set; }

        [JsonProperty("input.CurrencyIsoCode")]
        public List<string> CurrencyIsoCode { get; set; }
    }
}
