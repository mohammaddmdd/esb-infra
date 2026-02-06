using Newtonsoft.Json;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Models.SubModels
{
    public class ResponseResultData
    {
        public string RequestedIban { get; set; }

        public string ReferenceNumber { get; set; }

        public string OriginalKey { get; set; }

        public string AccountNumber { get; set; }

        public string AccountStatus { get; set; }

        public string AccountComment { get; set; }

        public List<AccountOwnerResult> AccountOwners { get; set; }

        public string PaymentCode { get; set; }

        public string PaymentCodeValid { get; set; }

        public string Reserve01 { get; set; }

        public string Reserve02 { get; set; }

        public string Reserve03 { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsGovernmentIban { get; set; }
    }
}
