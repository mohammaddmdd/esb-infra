using System.Collections.Generic;

namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Models.SubModels
{
    public class ResponseData
    {
        public bool? PaymentCodeValid { get; set; }
        public string PaymentCode { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public string AccountName { get; set; }
        public string ReferenceNumber { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string AccountType { get; set; }
        public List<SharedCustomerResponse> SharedCustomers { get; set; }
    }
}
