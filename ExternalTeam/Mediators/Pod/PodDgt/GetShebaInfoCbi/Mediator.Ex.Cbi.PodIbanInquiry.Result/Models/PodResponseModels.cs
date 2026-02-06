using System.Collections.Generic;

namespace Mediator.Ex.Cbi.PodIbanInquiry.Result.Models
{
    public class PodResponse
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

        public PodResultShebaInfo Result { get; set; }
    }

    public class PodResultShebaInfo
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

    public class PodResultAccountOwner
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }
    }
}
