using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResponseModels
{
    internal class ResponseAccountInfo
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

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("pasargadCustomerNumber")]
        public string PasargadCustomerNumber { get; set; }

        [JsonProperty("accountState")]
        public string AccountState { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("depositable")]
        public bool? Depositable { get; set; }

    }
}
