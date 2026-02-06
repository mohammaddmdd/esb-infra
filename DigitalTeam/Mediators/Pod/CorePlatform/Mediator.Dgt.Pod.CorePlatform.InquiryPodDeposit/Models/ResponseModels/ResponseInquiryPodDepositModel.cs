using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResponseModels
{
    public class ResponseInquiryPodDeposit
    {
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

        [JsonProperty("cardNumber")]
        public string CardNumber { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("pasargadCustomerNumber")]
        public string PasargadCustomerNumber { get; set; }

        [JsonProperty("accountState")]
        public string AccountState { get; set; }

        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("depositType")]
        public long? DepositType { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("withdrawableAmount")]
        public decimal? WithdrawableAmount { get; set; }

        [JsonProperty("owners")]
        public List<ResponseOwners> Owners { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("depositable")]
        public bool? Depositable { get; set; }
    }
}

