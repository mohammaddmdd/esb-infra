using System.Collections.Generic;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models.SubModels
{
    public class ResponseChequeInquiryStatus
    {
        public string IBAN { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchCode { get; set; }
        public List<ResponsePersonInquiryStatus> AccountOwnerInquiryStatus { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
    }
    public class ResponsePersonInquiryStatus
    {
        public string Name { get; set; }
        public string LastUpdate { get; set; }
        public string Status { get; set; }

    }
}
