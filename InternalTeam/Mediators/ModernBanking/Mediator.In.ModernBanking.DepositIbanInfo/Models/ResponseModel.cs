
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.DepositIbanInfo.Models
{
    
    public class ResponseModel {
        [JsonProperty("requestedIban")]
        public string RequestedIban { get; set; }
        
        [JsonProperty("accountStatus")]
        public string AccountStatus { get; set; }

        [JsonProperty("accountStatusName")]
        public string AccountStatusName { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("paymentIdValid")]
        public string PaymentIdValid { get; set; }

        [JsonProperty("accountOwners")]
        public List<AccountOwnersData> AccountOwners { get; set; }
    }

    public class AccountOwnersData
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }
    }


   public class ErrorResponseModel
    {
       
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

    }

    
}
