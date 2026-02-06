using Newtonsoft.Json;
using System;
using System.Collections.Generic;


namespace Mediator.ModernBanking.UserAccessInfo
{
  

   public class CustomerInfo
    {
        public string UserAccessId { get; set; }
        public string UserName { get; set; }
        public string Subsystem { get; set; }
        public string AuthenticationMethod { get; set; }
        public string State { get; set; }
    }


    public class ErrorResponseModel
    {
        public Validations validations { get; set; }
        public string code { get; set; }
        public string message { get; set; }
      
    }

    public class Validations
    {
        [JsonProperty("input.AuthenticationMethod")]
        public string[] inputAuthenticationMethod { get; set; }
        [JsonProperty("input.CustomerNumber")]
        public string[] inputCustomerNumber { get; set; }
        [JsonProperty("input.Subsystem")]
        public string[] inputSubsystem { get; set; }
    }

}
