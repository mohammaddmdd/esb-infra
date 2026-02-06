using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResponseModels
{
    public class ResponsePodValidationAccount
    {
        [JsonProperty("accountUsageType")]
        public string AccountUsageType { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("depositable")]
        public bool? Depositable { get; set; }

        [JsonProperty("withdrawAmount")]
        public decimal? WithdrawAmount { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("newAccountState")]
        public string NewAccountState { get; set; }

        [JsonProperty("depositNumberName")]
        public string DepositNumberName { get; set; }

        [JsonProperty("validForTransaction")]
        public bool? ValidForTransaction { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("metadata")]
        public string Metadata { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("signature")]
        public string Signature { get; set; }


    }
}