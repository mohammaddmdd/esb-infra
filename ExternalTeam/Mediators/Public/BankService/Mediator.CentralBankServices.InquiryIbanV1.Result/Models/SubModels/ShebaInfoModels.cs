
using System.Collections.Generic;

namespace Mediator.CentralBankServices.InquiryIbanV1.Result.Models.SubModels
{
    public class PodShebaInfo
    {
        public string RequestedIban { get; set; }
        public string ReferenceNumber { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountStatusCode { get; set; }
        public string PaymentCode { get; set; }
        public string PaymentCodeValid { get; set; }
        public string AccountComment { get; set; }
        public string AccountName { get; set; }
        public List<PodResultAccountOwner> AccountOwners { get; set; }
    }
}
