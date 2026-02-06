using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels
{
    public class ResponseShebaInfo
    {
        [JsonProperty("requestedIban")]
        public string RequestedIban { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("accountStatus")]
        public string AccountStatus { get; set; }

        [JsonProperty("accountStatusCode")]
        public string AccountStatusCode { get; set; }

        [JsonProperty("accountName")]
        public string AccountName { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("paymentCode")]
        public string PaymentCode { get; set; }

        [JsonProperty("paymentCodeValid")]
        public string PaymentCodeValid { get; set; }

        [JsonProperty("accountComment")]
        public string AccountComment { get; set; }

        [JsonProperty("accountOwners")]
        public List<ResponseAccountOwner> AccountOwners { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }

        [JsonProperty("newAccountState")]
        public string NewAccountState { get; set; }

        [JsonProperty("customerType")]
        public string CustomerType { get; set; }
    }
}
