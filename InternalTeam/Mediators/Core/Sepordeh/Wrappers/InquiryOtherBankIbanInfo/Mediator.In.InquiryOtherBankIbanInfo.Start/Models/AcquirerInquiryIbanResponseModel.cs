using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start.Models
{
    public class AcquirerInquiryIbanResponseModel
    {
        public ResultData ResultData { get; set; }
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }


    public class AccountOwnersItem
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class ResultData
    {
        public string RequestedIban { get; set; }
        public string ReferenceNumber { get; set; }
        public string OriginalKey { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public List<AccountOwnersItem> AccountOwners { get; set; }
        public string PaymentCode { get; set; }
        public string PaymentCodeValid { get; set; }
        public string Reserve01 { get; set; }
        public string Reserve02 { get; set; }
        public string Reserve03 { get; set; }
    }

    

}
