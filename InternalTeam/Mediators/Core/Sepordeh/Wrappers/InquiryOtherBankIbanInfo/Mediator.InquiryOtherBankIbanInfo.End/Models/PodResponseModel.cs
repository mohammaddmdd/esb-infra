using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.InquiryOtherBankIbanInfo.End.Models
{
    public class PodResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public PodResultData ResultData { get; set; }
    }
    public class PodResultData
    {
        public string ReferenceNumber { get; set; }
        public int? Count { get; set; }
        public string Ott { get; set; }
        public ResultShebaInfo Result { get; set; }
    }
    public class ResultShebaInfo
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
        public List<ResultAccountOwner> AccountOwners { get; set; }
    }
    public class ResultAccountOwner
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
