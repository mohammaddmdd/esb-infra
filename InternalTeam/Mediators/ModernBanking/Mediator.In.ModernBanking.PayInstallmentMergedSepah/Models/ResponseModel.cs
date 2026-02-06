using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.PayInstallmentMergedSepah.Models
{
    public class SuccessResponseModel
    {
        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }
        [JsonProperty("documentNumber")]
        public string DocumentNumber { get; set; }
        [JsonProperty("transactionCode")]
        public string TransactionCode { get; set; }
    }
    public class UnsuccessResponseModel
    {
        [JsonProperty("validations")]
        public Dictionary<string, List<string>> Validations { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}