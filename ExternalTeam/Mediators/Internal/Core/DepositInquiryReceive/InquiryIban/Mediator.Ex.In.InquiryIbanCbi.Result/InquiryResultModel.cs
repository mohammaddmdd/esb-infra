using System.Collections.Generic;

namespace Mediator.Ex.In.InquiryIbanCbi.Result
{
    public class InquiryResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public bool PaymentCodeValid { get; set; }
        public string DepositNumber { get; set; }
        public string PaymentCode { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public string Iban { get; set; }
        public string AccountType { get; set; }
        public string CodeType { get; set; }
        public bool InquiryValid { get; set; }
        public List<Inquiry> InquiryList { get; set; }
        public List<SharedCustomer> SharedCustomers { get; set; }

    }
    public class Inquiry
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string InquiryCode { get; set; }
        public bool IsValid { get; set; }
    }

    public class SharedCustomer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }       
    }
}
