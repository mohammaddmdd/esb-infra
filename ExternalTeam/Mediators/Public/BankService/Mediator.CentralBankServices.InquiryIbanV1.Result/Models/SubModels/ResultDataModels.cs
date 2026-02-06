
using System.Collections.Generic;

namespace Mediator.CentralBankServices.InquiryIbanV1.Result.Models.SubModels
{
    public class ResultData
    {
        public bool? PaymentCodeValid { get; set; }
        public string PaymentCode { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string AccountType { get; set; }
        public List<ShareCustomer> SharedCustomers { get; set; }

    }
    public class PodResultData
    {
        public string ReferenceNumber { get; set; }
        public int? Count { get; set; }
        public string Ott { get; set; }
        public PodShebaInfo Result { get; set; }
    }
}
