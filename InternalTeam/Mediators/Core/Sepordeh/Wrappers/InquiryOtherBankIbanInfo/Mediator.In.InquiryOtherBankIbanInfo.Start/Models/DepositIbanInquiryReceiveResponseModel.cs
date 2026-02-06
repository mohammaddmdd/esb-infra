using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start.Models
{
    public class DepositIbanInquiryReceiveResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        public DepositIbanInquiryReceiveResultData ResultData { get; set; }
    }

    public class DepositIbanInquiryReceiveResultData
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
        public List<ShareCustomer> SharedCustomers { get; set; }

       
    }
    public class ShareCustomer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CheckActivityStatus { get; set; }
        public string NotRegistered { get; set; }
        public string SpecialReal { get; set; }
        public string IsSpecial { get; set; }
        public string Real { get; set; }
        public string Id { get; set; }
        public bool? LiveStatus { get; set; }
        public string Title { get; set; }
    }
}
