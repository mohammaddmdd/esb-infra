using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Models
{
    public class Response
    {
        public string RequestedIban { get; set; }
       
        public string OriginalKey { get; set; }

        public string AccountNumber { get; set; }

        public string AccountStatus { get; set; }

        public string AccountComment { get; set; }

        [JsonProperty("accountOwner")]
        public List<AccountOwner> AccountOwners { get; set; }

        public string PaymentCode { get; set; }

        public string PaymentId { get; set; }

        public string PaymentCodeValid { get; set; }

        public string PaymentIdValid { get; set; }

        public string ReferenceNumber { get; set; }

        public string ErrorCode { get; set; }

        public string Reserve01 { get; set; }

        public string Reserve02 { get; set; }

        public string Reserve03 { get; set; }      
    } 
}
